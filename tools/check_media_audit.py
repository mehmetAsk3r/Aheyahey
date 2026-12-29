"""Run with python -B tools/check_media_audit.py. Only temporary synthetic samples are used."""
from pathlib import Path
from tempfile import TemporaryDirectory
import hashlib
import json
import subprocess
import unittest

from media_audit import audit, report


class AuditChecks(unittest.TestCase):
    def test_isolated_depot(self):
        with TemporaryDirectory() as folder:
            root = Path(folder).resolve()
            private = root / 'PrivateMedia'
            private.mkdir()
            art = root / 'Sources' / 'Artwork'
            art.mkdir(parents=True)
            (art / 'credits.json').write_text('[]')
            key = 'a' * 32 + '.mp3'
            source = root / 'Sources' / 'sample.mp3'
            subprocess.run(['ffmpeg', '-v', 'error', '-nostdin', '-f', 'lavfi', '-i',
                            'anullsrc=r=48000:cl=stereo', '-t', '1', '-b:a', '64k', str(source)], check=True)
            content = source.read_bytes()
            sha = hashlib.sha256(content).hexdigest()
            manifest = dict(sourceFile='Sources/sample.mp3', key=key, sha256=sha, outputSha256=sha, plan=1)
            (root / 'AHE-071.json').write_text(json.dumps([manifest]))
            row = dict(id=1, key=key, kind=1, bytes=len(content), mime='audio/mpeg',
                       song=1, level=1, ms=1000, songMs=1000, kbps=64)
            (private / key).write_bytes(content)
            clean = audit(root, [row], [])
            self.assertFalse(clean['duplicates'])
            self.assertTrue(all(not r['issues'] for r in clean['records']))
            duplicate = 'b' * 32 + '.mp3'
            broken = 'c' * 32 + '.mp3'
            (private / duplicate).write_bytes(content)
            (private / broken).write_bytes(b'invalid')
            manifest['outputSha256'] = '0' * 64
            (root / 'AHE-071.json').write_text(json.dumps([manifest]))
            rows = [dict(row, level=2, songMs=9100, kbps=320),
                    dict(row, id=2, key=broken), dict(row, id=3, key='d' * 32 + '.mp3'),
                    dict(row, id=4, key='../bad.mp3'), dict(song=5, level=1)]
            result = audit(root, rows, [])
            issues = {r.get('id'): r['issues'] for r in result['records'] if r['scope'] == 'catalog'}
            for problem in ['plan_mismatch', 'hash_mismatch', 'duration_mismatch', 'bitrate_mismatch']:
                self.assertIn(problem, issues[1])
            self.assertIn('corrupt', issues[2])
            self.assertIn('missing', issues[3])
            self.assertIn('unsafe_key', issues[4])
            self.assertIn('missing_link', issues[None])
            self.assertEqual(len(result['duplicates']), 1)
            self.assertIn(('unregistered', duplicate), result['duplicates'][0])
            self.assertIn('plan_mismatch', report(result))


if __name__ == '__main__':
    unittest.main()
