"""AHE-072/074. Python 3.11+, sqlcmd, FFmpeg and ffprobe. Read-only SQL and media."""
import argparse
import hashlib
import json
import os
import re
import subprocess
import sys
from collections import defaultdict
from datetime import datetime
from pathlib import Path

FORMATS = {
    '.mp3': ('mp3', 'mp3', 'audio/mpeg'), '.flac': ('flac', 'flac', 'audio/flac'),
    '.aac': ('aac', 'aac', 'audio/aac'), '.m4a': ('mov', 'aac', 'audio/mp4'),
    '.png': ('png_pipe', 'png', 'image/png'), '.webp': ('webp_pipe', 'webp', 'image/webp'),
    '.jpg': ('jpeg_pipe', 'mjpeg', 'image/jpeg')
}
FORMATS['.jpeg'] = FORMATS['.jpg']
PLANS = {1: ('Free', 64), 2: ('Standard', 128), 3: ('Premium', 320), 4: ('Diamond', None)}


def catalog(database):
    query = """SET NOCOUNT ON;
    SELECT (SELECT m.Id AS id,m.StorageKey AS [key],m.FileSize AS bytes,m.ContentType AS mime,
        m.MediaType AS kind,m.Bitrate AS kbps,DATEDIFF_BIG(ms,CONVERT(time,'00:00'),m.Duration) AS ms,
        s.Id AS song,s.RequiredLevel AS level,DATEDIFF_BIG(ms,CONVERT(time,'00:00'),s.Duration) AS songMs
        FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
    FROM MediaAssets m LEFT JOIN Songs s ON s.AudioAssetId=m.Id ORDER BY m.Id,s.Id;
    SELECT (SELECT s.Id AS song, s.RequiredLevel AS level FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
    FROM Songs s WHERE s.AudioAssetId IS NULL;"""
    args = ['sqlcmd', '-S', r'.\SQLEXPRESS', '-E', '-C', '-d', database, '-b', 
            '-w', '8192', '-y', '0', '-f', '65001', '-Q', query]
    data = subprocess.check_output(args, timeout=30, encoding='utf-8-sig')
    return [json.loads(line) for line in data.splitlines() if line.strip()]


def inspect(path, base, expected=None):
    info = {'file': str(path.relative_to(base)), 'issues': []}
    issues = info['issues']
    if '..' in path.parts or not path.resolve().is_relative_to(base.resolve()) or path.is_symlink():
        issues.append('unsafe_path')
        return info
    if not path.is_file():
        issues.append('missing')
        return info
    ext = path.suffix.lower()
    try:
        info['bytes'] = path.stat().st_size
        with path.open('rb') as f:
            if ext == '.part':
                issues.append('partial')
                if f.read(4) != b'fLaC':
                    return info
                ext = '.flac'
                f.seek(0)
            if ext not in FORMATS:
                issues.append('unknown_format')
                return info
            info['sha256'] = hashlib.file_digest(f, 'sha256').hexdigest()
        if expected and info['sha256'] != expected:
            issues.append('hash_mismatch')
        demux, codec, mime = FORMATS[ext]
        inp = ['-v', 'error', '-protocol_whitelist', 'file', '-f', demux, '-threads', '1',
               '-max_pixels', '25000000', '-i', str(path)]
        raw = subprocess.check_output(['ffprobe', *inp, '-show_streams', '-show_format', '-of', 'json'],
                                      timeout=60, stderr=subprocess.DEVNULL)
        probe = json.loads(raw)
        # A cover image in a source FLAC is not a second audio track.
        stream, = [s for s in probe['streams'] if not s.get('disposition', {}).get('attached_pic')]
        mapping = '0:a:0' if mime.startswith('audio/') else '0:v:0'
        info.update(codec=stream['codec_name'], mime=mime)
        if info['codec'] != codec or stream['codec_type'] != ('audio' if mime.startswith('audio') else 'video'):
            issues.append('codec_mismatch')
        if mime.startswith('audio'):
            seconds = float(probe['format']['duration'])
            if not 0 < seconds < 86400:
                raise ValueError()
            info.update(seconds=round(seconds, 4), hz=int(stream['sample_rate']),
                        bits=int(stream.get('bits_per_raw_sample') or 0) or None,
                        kbps=round(int(stream.get('bit_rate') or probe['format']['bit_rate']) / 1000))
        subprocess.run(['ffmpeg', '-nostdin', '-xerror', *inp, '-map', mapping, '-f', 'null', '-'],
                       timeout=120, check=True, stderr=subprocess.DEVNULL)
        info['decoded'] = True
    except subprocess.TimeoutExpired:
        issues.append('timeout')
    except (subprocess.CalledProcessError, ValueError, KeyError, TypeError):
        issues.append('corrupt')
    except PermissionError:
        issues.append('unreadable')
    return info


def validate(info, row):
    issues = info['issues']
    if not info.get('decoded'):
        return
    if row['bytes'] != info['bytes'] or row['mime'] != info['mime'] or (
            row['kind'] != (1 if info['mime'].startswith('audio/') else 2)):
        issues.append('metadata_mismatch')
    if 'seconds' in info:
        if any(abs(info['seconds'] * 1000 - row.get(k, -10000)) > 250
               for k in (['ms', 'songMs'] if 'song' in row else ['ms'])):
            issues.append('duration_mismatch')
        # Uploads store truncated file average, imported CBR tracks store nominal audio rate.
        file_rate = int(info['bytes'] * 8 / (row.get('ms') or 1))
        if info['codec'] == 'mp3' and row.get('kbps') not in (info['kbps'], file_rate):
            issues.append('bitrate_mismatch')
    if 'song' in row:
        level = row['level']
        name, rate = PLANS.get(level, ('?', 0))
        info['plan'] = name
        if level == 4:
            if info['codec'] != 'flac':
                issues.append('plan_mismatch')
        elif info['codec'] != 'mp3' or info.get('kbps') != rate:
            issues.append('plan_mismatch')


def audit(root, rows, tests):
    private = root / 'PrivateMedia'
    sources = root / 'Sources'
    artwork = sources / 'Artwork'
    audio = json.loads((root / 'AHE-071.json').read_text(encoding='utf-8-sig'))
    images = json.loads((artwork / 'credits.json').read_text(encoding='utf-8-sig'))
    if private.resolve() != private.absolute() or sources.resolve() != sources.absolute():
        raise ValueError('Refusing redirected media directories')
    expected = {}
    records = []
    known_sources = set()
    for entry in audio + images:
        music = 'sourceFile' in entry
        path = root / entry['sourceFile'] if music else artwork / entry['f']
        if not path.is_relative_to(sources):
            raise ValueError('Invalid source path')
        known_sources.add(path)
        key = entry['key'] if music else entry['k']
        info = inspect(path, sources, entry['sha256'])
        info.update(scope='source', key=key)
        if key in expected:
            info['issues'].append('duplicate_manifest_key')
        expected[key] = entry
        records.append(info)
    for folder in (sources, sources / 'OpenGoldberg', sources / 'OpenWTC', artwork):
        if folder.is_dir() and folder.resolve().is_relative_to(sources.resolve()):
            for p in sorted(folder.iterdir()):
                if p not in known_sources and p.suffix.lower() in (*FORMATS, '.part'):
                    records.append(dict(inspect(p, sources), scope='extra_source'))
    keys = set()
    for scope, entries in [('catalog', rows), ('test', tests)]:
        for row in entries:
            key = row.get('key', '')
            if not re.fullmatch(r'[0-9a-f]{32}\.[a-z0-9]{2,5}', key):
                records.append(dict(scope=scope, song=row.get('song'), id=row.get('id'),
                                    issues=['unsafe_key' if key else 'missing_link']))
                continue
            keys.add(key)
            ref = expected.get(key, {}) if scope == 'catalog' else {}
            info = inspect(private / key, private, ref.get('outputSha256', ref.get('sha256')))
            info.update(scope=scope, id=row['id'], song=row.get('song'))
            validate(info, row)
            if ref and info.get('decoded') and 'seconds' in ref and (
                    abs(info.get('seconds', -1) - float(ref['seconds'])) > 0.25 or
                    info['codec'] != ref['codec'] or info['bytes'] != ref['bytes']):
                info['issues'].append('manifest_metadata')
            if ref.get('plan') and ref['plan'] != row.get('level'):
                info['issues'].append('manifest_level')
            if ref.get('codec') == 'flac' and info.get('decoded') and (
                    info['hz'] != int(ref['sample_rate']) or info['bits'] != int(ref['bits_per_raw_sample'])):
                info['issues'].append('resolution_mismatch')
            records.append(info)
    for key in expected.keys() - {r.get('key') for r in rows}:
        records.append(dict(scope='catalog', file=key, issues=['missing_db_record']))
    if private.is_dir():
        for p in sorted(private.iterdir()):
            if p.name not in keys:
                records.append(dict(inspect(p, private), scope='unregistered'))
    # Diamond originals may intentionally match their lossless copies.
    hashes = defaultdict(set)
    for r in records:
        if 'sha256' in r:
            area = 'sources' if r['scope'] in ('source', 'extra_source') else 'private'
            hashes[area, r['sha256']].add((r['scope'], r['file']))
    groups = [sorted(files) for files in hashes.values() if len({f for _, f in files}) > 1]
    return dict(created=datetime.now().astimezone().isoformat(), records=records, duplicates=groups)


def report(result):
    lines = ['# Aheyahey | AHE-072 ve AHE-074', '', result['created'], '',
             'Süre toleransı 250 ms. Aynı alandaki farklı dosyalar SHA-256 ile karşılaştırılır.',
             'Kaynak ile kayıpsız çıktı eşleşmesi tekrar sayılmaz.', '']
    lines += ['| Alan | Kayıt | Eksik | Bozuk | Bulgulu |', '|---|---:|---:|---:|---:|']
    for label, scope in [('Katalog','catalog'), ('Kaynak','source'), ('Diğer kaynak','extra_source'),
                         ('Test','test'), ('Kayıtsız','unregistered')]:
        batch = [r['issues'] for r in result['records'] if r['scope'] == scope]
        lines.append(f"| {label} | {len(batch)} | {sum('missing' in b for b in batch)} | "
                     f"{sum('corrupt' in b for b in batch)} | {sum(bool(b) for b in batch)} |")
    lines += ['', f"**Yinelenen gruplar** {len(result['duplicates'])}", '',
              'partial = yarım dosya, hash_mismatch = içerik değişmiş, plan_mismatch = paket uyumsuz.', '']
    for scope, label in [('catalog','Katalog'), ('source','Kaynak'), ('extra_source','Katalog dışı kaynak'),
                         ('test','Test'), ('unregistered','Depoda kayıtsız')]:
        items = [r for r in result['records'] if r['scope'] == scope]
        lines += [f'## {label} ({len(items)})', '', '| ID | Paket | Dosya | Codec | sn | kbps | Hz | bit | Bulgular |',
                  '|---|---|---|---|---:|---:|---:|---:|---|']
        for r in items:
            values = [str(r.get(k) or '').replace('|', ' ').replace('<', '&lt;') for k in
                      ('id','plan','file','codec','seconds','kbps','hz','bits')]
            lines.append('| ' + ' | '.join(values + [', '.join(r['issues']) or 'OK']) + ' |')
        lines.append('')
    lines += ['## Aynı içeriğe sahip dosya grupları', '']
    for group in result['duplicates']:
        lines.append('- ' + ', '.join(f'{scope} / {name}' for scope, name in group))
    if not result['duplicates']:
        lines.append('Yok')
    return '\n'.join(lines) + '\n'


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--include-tests', action='store_true', help='Classify shared AheyaheyAuthTests files separately')
    args = parser.parse_args()
    root = Path(os.environ['LOCALAPPDATA']) / 'Aheyahey'
    result = audit(root, catalog('AheyaheyApiDev'), catalog('AheyaheyAuthTests') if args.include_tests else [])
    directory = root / 'Reports'
    directory.mkdir(exist_ok=True)
    name = datetime.now().strftime('media-%Y%m%d-%H%M%S-%f')
    for ext, text in [('json', json.dumps(result, ensure_ascii=False, indent=2)), ('md', report(result))]:
        dest = directory / (name + '.' + ext)
        with dest.open('x', encoding='utf-8') as f:
            f.write(text)
        print(dest)
    bad = [r for r in result['records'] if r['issues'] or r['scope'] == 'unregistered']
    print(f"{len(bad)} findings, {len(result['duplicates'])} duplicate groups")
    sys.exit(1 if bad or result['duplicates'] else 0)
