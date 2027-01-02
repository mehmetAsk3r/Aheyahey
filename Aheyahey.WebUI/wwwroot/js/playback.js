(() => {
  const $ = (selector) => document.querySelector(selector);
  const audio = $('#player audio'),
    dialog = $('#library'),
    query = $('#query');
  const tracks = [...document.querySelectorAll('.track')];
  const toggle = $('#toggle'),

    seek = $('#seek'),
    volume = $('#volume');
  const notice = $('#notice'),
    csrf = $('#player input[type=hidden]').value;
  let listen = $('#listen');
  let record = $('[data-detail]');
  let canvas = $('#spectrum') || $('#record-spectrum');
  const onRecord = () => record && tracks[current]?.dataset.id === record.dataset.detail;
  const showSpectrum = () => onRecord() || document.body.classList.contains('focus');
  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  let context, analyser, bins, frame;
  function draw() {
    frame = null;
    if (!analyser || audio.paused || reduced.matches || !showSpectrum()) return;
    analyser.getByteFrequencyData(bins);
    const pen = canvas.getContext('2d');
    pen.clearRect(0, 0, canvas.width, canvas.height);
    pen.fillStyle = '#fff2ec';
    for (let i = 0; i < 80; i++) {
      const h = 3 + bins[Math.floor(2 ** (i / 10))] * 0.46;
      pen.fillRect(i * 12, 64 - h / 2, 5, h);
    }
    frame = requestAnimationFrame(draw);
  }
  function enableSpectrum() {
    if (!canvas || reduced.matches || !window.AudioContext) return;
    try {
      if (!context) {
        context = new AudioContext();
        analyser = context.createAnalyser();
        analyser.fftSize = 1024;
        bins = new Uint8Array(analyser.frequencyBinCount);
        analyser.connect(context.destination);
        context.createMediaElementSource(audio).connect(analyser);
      }
      if (context.state === 'suspended') context.resume().catch(() => {});
      if (!frame) draw();
    } catch {
      /* Native audio still works when analysis is unavailable. */
    }
  }
  if ($('#expand'))
    $('#expand').addEventListener('click', () => {
      if (document.body.classList.contains('focus')) enableSpectrum();
    });
  let current = 0,
    pending = false,
    session = 0,
    timer;
  function message(text) {
    notice.textContent = text;
    clearTimeout(timer);
    timer = setTimeout(() => (notice.textContent = ''), 5000);
  }
  function library() {
    if ($('dialog[open]')) return;
    query.value = '';
    query.oninput();
    dialog.showModal();
    query.focus();
  }
  document.querySelectorAll('[data-library],[data-search]').forEach((b) => (b.onclick = library));
  $('#dismiss').onclick = () => dialog.close();
  dialog.onclick = (e) => {
    if (e.target === dialog && !dialog.matches(':hover')) dialog.close();
  };
  query.oninput = () => {
    const term = query.value.trim().toLocaleLowerCase('tr');
    tracks.forEach(
      (t) => (t.hidden = !t.querySelector('.info').textContent.toLocaleLowerCase('tr').includes(term)),
    );
    $('#no-results').hidden = !tracks.length || tracks.some((t) => !t.hidden);
  };
  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape' && dialog.open) {
      e.preventDefault();
      dialog.close();
      return;
    }
    if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
      e.preventDefault();
      library();
    }
    if (e.code === 'Space' && e.target === document.body && !$('dialog[open]') && !e.repeat) {
      e.preventDefault();
      toggle.click();
    }
  });
  const time = (seconds) =>
    Math.floor(seconds / 60) + ':' + String(Math.floor(seconds % 60)).padStart(2, '0');
  function progress() {
    const duration = Number.isFinite(audio.duration)
      ? audio.duration
      : Number(tracks[current]?.dataset.duration || 0);
    seek.max = duration || 1;
    seek.value = audio.currentTime;
    seek.disabled = !!audio.error || !Number.isFinite(audio.duration);
    seek.style.setProperty('--value', (100 * seek.value) / seek.max + '%');
    $('.timeline time').textContent = time(audio.currentTime);
    $('.timeline time:last-child').textContent = time(duration);
    seek.setAttribute('aria-valuetext', time(audio.currentTime) + ' / ' + time(duration));
  }
  function update() {
    const active = !audio.paused && !audio.ended;
    document.body.classList.toggle('playing', active);
    if (active && !frame) draw();
    toggle.setAttribute('aria-label', active ? 'Duraklat' : 'Oynat');
    toggle.querySelector('use').setAttribute('href', active ? '#ic-pause' : '#ic-play');
    if (record) {
      record.classList.toggle('spinning', active && onRecord());
      for (const skip of record.querySelectorAll('[data-skip]'))
        skip.disabled = !onRecord() || !Number.isFinite(audio.duration) || !!audio.error;
      if (!onRecord()) {
        listen.querySelector('use').setAttribute('href', '#ic-play');
        listen.querySelector('span').textContent = 'Dinle';
        return;
      }
    }
    if (listen) {
      listen.querySelector('use').setAttribute('href', active ? '#ic-pause' : '#ic-play');
      listen.querySelector('span').textContent = active
        ? 'Duraklat'
        : audio.currentTime && !audio.ended
          ? 'Devam et'
          : record ? 'Dinle' : 'Dinlemeye başla';
    }
  }
  const failure = $('#playback-error');
  const recover = $('#recover');
  $('#dismiss-error').onclick = () => failure.close();

  function showFailure(status) {
    const id = tracks[current]?.dataset.id;
    const actions = {
      401: ['Oturumun sona erdi', 'Bu parçaya dönmek için yeniden giriş yap.', 'Giriş yap', '/Auth/Login?songId=' + id],
      403: ['Paket erişimi gerekli', 'Bu şarkıyı dinlemek için gereken paketi kontrol et.', 'Paketleri karşılaştır', '/Auth/AccessDenied?songId=' + id],
      404: ['Şarkıya ulaşılamıyor', 'Parça kaldırılmış veya yayından çekilmiş olabilir.', 'Kataloğa dön', '/#catalog'],
      400: ['Sayfayı yenile', 'İstek doğrulanamadı. Sayfayı yenileyip tekrar dene.', 'Yenile', location.href],
      429: ['Biraz bekle', 'Çok sık istek gönderildi. Biraz sonra tekrar dene.', 'Tekrar dene'],
    };
    const [title, description, label, url] = actions[status] ||
      ['Ses yüklenemedi', 'Bağlantını kontrol edip parçayı yeniden başlatabilirsin.', 'Tekrar dene'];
    if (status === 401 || status === 403) audio.pause();
    $('#failure-title').textContent = title;
    $('#failure-message').textContent = description;
    recover.textContent = label;
    recover.onclick = () => {
      failure.close();
      if (status === 400) location.reload();
      else if (url) location.assign(url);
      else start(current);
    };
    if (!failure.open) failure.showModal();
    recover.focus();
  }

  // Native media errors hide the HTTP status. Check access without starting another stream.
  async function streamFailure() {
    const run = session;
    const id = tracks[current]?.dataset.id;
    if (!id || !audio.error) return;
    update();
    progress();
    let status;
    try {
      const result = await fetch('/Song/Detail/' + id, {
        headers: { Accept: 'application/json' }, cache: 'no-store', signal: AbortSignal.timeout(6000),
      });
      status = result.status;
    } catch { /* Network failure uses the retry action. */ }
    if (session === run && audio.error) showFailure(status);
  }

  async function post(url) {
    const r = await fetch(url, { method: 'POST', headers: { RequestVerificationToken: csrf } });
    if (!r.ok) throw r;
    return r;
  }
  function unlock(row) {
    const modal = $('#unlock');
    modal.querySelector('h2').textContent = row.querySelector('.info strong').textContent;
    modal.querySelector('strong').textContent = row.querySelector('.tier').textContent;
    modal.querySelector('a').href = '/Auth/AccessDenied?songId=' + row.dataset.id;
    modal.showModal();
  }
  async function start(index) {
    if (pending) return;
    if (!tracks.length) {
      library();
      return;
    }
    const selected = tracks[index];
    if (selected.dataset.action === 'login') {
      location.assign('/Auth/Login?songId=' + selected.dataset.id);
      return;
    }
    if (selected.dataset.action === 'locked') {
      unlock(selected);
      return;
    }
    if (record || document.body.classList.contains('focus')) enableSpectrum();
    pending = true;
    const run = ++session;
    audio.pause();
    audio.onplaying = null;
    audio.removeAttribute('src');
    audio.load();
    current = index;
    const row = tracks[index],
      id = row.dataset.id;
    if (row.dataset.album) updateCover(row);
    $('.now .info').replaceChildren(...row.querySelector('.info').cloneNode(true).children);
    tracks.forEach((t) => t.setAttribute('aria-current', String(t === row)));
    progress();
    message('');
    try {
      const { playbackId } = await (await post('/Song/Playback/' + id)).json();
      audio.onplaying = async () => {
        audio.onplaying = null;
        try {
          await post('/Song/Play/' + id + '/' + playbackId);
        } catch (error) {
          if (session !== run) return;
          if ([401, 403].includes(error.status)) showFailure(error.status);
          else message('Dinleme kaydedilemedi.');
        }
      };
      audio.src = '/Song/Stream/' + id + '?playbackId=' + playbackId;
      await audio.play();
    } catch (e) {
      if (e.name === 'NotAllowedError') message('Oynat düğmesine tekrar basın.');
      else if (!audio.error) showFailure(e.status);
    } finally {
      pending = false;
      update();
    }
  }
  tracks.forEach(
    (t, i) =>
      (t.onclick = () => {
        dialog.close();
        start(i);
      }),
  );
  $('#catalog')?.addEventListener('click', (event) => {
    const locked = event.target.closest('.lock-action');
    if (locked) return unlock(locked.closest('.song-row'));
    const row = event.target.closest('.song-start')?.closest('.song-row');
    if (!row || pending) return;
    let index = tracks.findIndex(t => t.dataset.id === row.dataset.id);
    if (index < 0) {
      // A filtered or later page can contain a song outside the initial queue.
      const track = document.createElement('button');
      track.className = 'track';
      track.dataset.id = row.dataset.id;
      track.dataset.action = 'play';
      track.dataset.duration = row.dataset.duration;
      track.dataset.album = row.dataset.album;
      const plan = document.createElement('small');
      plan.className = 'tier';
      plan.textContent = row.querySelector('.tier').textContent;
      track.append(row.querySelector('svg').cloneNode(true), row.querySelector('.info').cloneNode(true), plan);
      dialog.querySelector('.empty-queue')?.remove();
      dialog.append(track);
      index = tracks.push(track) - 1;
      track.onclick = () => { dialog.close(); start(index); };
    }
    tracks[index].dataset.action = 'play';
    if (current === index && audio.src) toggle.click();
    else start(index);
  });
  function markPlaying() {
    document.querySelectorAll('.song-row').forEach(row => {
      const active = !audio.paused && row.dataset.id === tracks[current]?.dataset.id;
      const button = row.querySelector('.song-start');
      if (!button) return;
      button.querySelector('span').textContent = active ? 'Duraklat' : 'Çal';
      button.setAttribute('aria-label', row.querySelector('strong').textContent + (active ? ' duraklat' : ' çal'));
      button.querySelector('use').setAttribute('href', active ? '#ic-pause' : '#ic-play');
      row.classList.toggle('is-playing', active);
    });
  }
  document.addEventListener('catalog:updated', markPlaying);
  audio.addEventListener('play', markPlaying);
  audio.addEventListener('pause', markPlaying);
  toggle.onclick = () => {
    if (pending) return;
    if (!audio.src || audio.ended || audio.error) start(current);
    else if (audio.paused) audio.play().catch(() => { if (!audio.error) showFailure(); });
    else audio.pause();
  };
  function updateCover(row) {
    const image = document.createElement('img');
    image.className = 'record-thumb';
    image.src = '/catalog/cover/' + row.dataset.album;
    image.alt = '';
    $('.thumb').replaceChildren(image);
  }
  function bindRecord() {
    const selected = tracks.findIndex(row => row.dataset.id === record.dataset.detail);
    if (!audio.src && selected >= 0) updateCover(tracks[selected]);
    $('#rate').value = String(audio.playbackRate);
    listen.onclick = () => onRecord() ? toggle.click() : start(selected);
    for (const skip of record.querySelectorAll('[data-skip]')) {
      skip.onclick = () => {
        if (onRecord() && Number.isFinite(audio.duration))
          audio.currentTime = Math.max(0, Math.min(audio.duration, audio.currentTime + Number(skip.dataset.skip)));
      };
    }
    $('#rate').onchange = e => {
      audio.defaultPlaybackRate = audio.playbackRate = Number(e.target.value);
    };
    syncSpeed();
  }
  audio.addEventListener('loadedmetadata', update);
  function syncSpeed() {
    record?.querySelector('.vinyl').getAnimations().find(a => a.animationName === 'spin-vinyl')
        ?.updatePlaybackRate(audio.playbackRate);
  }
  audio.addEventListener('ratechange', syncSpeed);
  if (record) bindRecord();
  else if (listen) listen.onclick = () => toggle.click();

  // Keep the audio element and its protected stream outside the changing view.
  if ($('#catalog')) {
    const main = $('#content'), homeTitle = document.title;
    const home = document.createDocumentFragment();
    let request, origin, scroll;
    function restoreHome() {
      request?.abort();
      if (!record) return;
      main.replaceChildren(home);
      document.title = homeTitle;
      record = null;
      listen = $('#listen');
      canvas = $('#spectrum');
      update();
      markPlaying();
      origin?.focus({ preventScroll: true });
      window.scrollTo(0, scroll);
    }
    async function openDetail(url, push) {
      request?.abort();
      const controller = request = new AbortController();
      try {
        const response = await fetch(url, {
          mode: 'same-origin', headers: { Accept: 'text/html' }, signal: controller.signal, cache: 'no-store'
        });
        if (!response.ok || response.redirected) throw Error();
        const page = new DOMParser().parseFromString(await response.text(), 'text/html');
        if (controller.signal.aborted) return;
        const detail = page.querySelector('#content [data-detail]');
        const nav = page.querySelector('#content .record-nav');
        if (!detail || !nav) throw Error();
        const id = detail.dataset.detail;
        const track = [...page.querySelectorAll('.track')].find(t => t.dataset.id === id);
        if (!track || track.dataset.action !== 'play') throw Error();
        if (!tracks.some(t => t.dataset.id === id)) {
          const index = tracks.push(track) - 1;
          track.onclick = () => { dialog.close(); start(index); };
          dialog.append(track);
        }
        if (push) history.pushState({ songDetail: true }, '', url);
        scroll = window.scrollY;
        home.append(...main.childNodes);
        main.append(nav, detail);
        document.title = page.title;
        record = detail;
        listen = $('#listen');
        canvas = $('#record-spectrum');
        nav.querySelector('[data-library]').onclick = library;
        bindRecord();
        if (onRecord()) enableSpectrum();
        update();
        window.scrollTo(0, 0);
        const title = $('#record-title');
        title.tabIndex = -1;
        title.focus({ preventScroll: true });
      } catch {
        if (!controller.signal.aborted) location.assign(url);
      }
    }
    document.addEventListener('click', e => {
      if (e.defaultPrevented || e.button || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
      const link = e.target.closest('a');
      if (!link || link.origin !== location.origin) return;
      if (record && link.pathname === '/' && !link.search && !link.closest('.record-nav')) {
        e.preventDefault();
        restoreHome();
        history.replaceState(null, '', link.href);
        if (link.hash) document.getElementById(link.hash.slice(1))?.scrollIntoView();
        else window.scrollTo(0, 0);
      } else if (record && link.closest('.record-nav')) {
        e.preventDefault();
        history.back();
      } else if (audio.src && link.matches('#catalog .song-meta') && !$('#catalog').hasAttribute('aria-busy')) {
        e.preventDefault();
        origin = link;
        openDetail(link.href, true);
      }
    });
    window.addEventListener('popstate', () => {
      if (history.state?.songDetail && !record) openDetail(location.href, false);
      else if (!history.state?.songDetail) restoreHome();
    });
  }
  const enabled = (id) => $(id).getAttribute('aria-pressed') === 'true';
  for (const id of ['#repeat', '#shuffle'])
    $(id).onclick = () => $(id).setAttribute('aria-pressed', String(!enabled(id)));
  function step(direction) {
    const candidates = tracks.map((track, i) => track.dataset.action === 'play' ? i : -1).filter(i => i >= 0);
    const n = candidates.length;
    if (n < 2) {
      if (audio.src && !audio.error) audio.currentTime = 0;
      else start(candidates[0] ?? 0);
      return;
    }
    const offset = enabled('#shuffle') ? 1 + Math.floor(Math.random() * (n - 1)) : direction;
    start(candidates[(candidates.indexOf(current) + n + offset) % n]);
  }
  $('#previous').onclick = () => step(-1);
  $('#next').onclick = () => step(1);
  audio.onended = () => {
    update();
    if (enabled('#repeat')) start(current);
    else if ((enabled('#shuffle') && tracks.filter(t => t.dataset.action === 'play').length > 1) || tracks.slice(current + 1).some(track => track.dataset.action === 'play')) step(1);
  };
  audio.onpause = audio.onplay = update;
  audio.addEventListener('playing', () => {
    const title = tracks[current]?.querySelector('strong')?.textContent;
    if (title) $('.now').setAttribute('aria-label', title + ' · Çalma sırasını aç');
  });
  audio.ontimeupdate = audio.ondurationchange = progress;
  audio.onerror = streamFailure;
  seek.oninput = () => (audio.currentTime = Number(seek.value));
  audio.onvolumechange = () => {
    const muted = audio.muted || !audio.volume;
    volume.value = muted ? 0 : audio.volume;
    volume.setAttribute('aria-valuetext', muted ? 'Sessiz' : '%' + Math.round(audio.volume * 100));
    volume.style.setProperty('--value', volume.value * 100 + '%');
    $('#mute use').setAttribute('href', muted ? '#ic-mute' : '#ic-sound');
    $('#mute').setAttribute('aria-label', muted ? 'Sesi aç' : 'Sessize al');
  };
  volume.oninput = () => {
    audio.muted = false;
    audio.volume = Number(volume.value);
  };
  $('#mute').onclick = () => {
    if (!audio.volume) audio.volume = 0.8;
    audio.muted = !audio.muted && Number(volume.value) > 0;
  };
  volume.oninput();
  audio.onvolumechange();
  progress();
})();
