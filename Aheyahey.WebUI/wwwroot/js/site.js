(() => {
  const hero = document.querySelector('#hero');
  if (!hero) return;
  const cards = [...document.querySelectorAll('.mood')];
  const sky = hero.querySelector('.sky');
  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  for (let i = 0; i < 32; i++) {
    const star = document.createElement('i');
    star.style.cssText =
      'left:' +
      Math.random() * 100 +
      '%;top:' +
      Math.random() * 95 +
      '%;animation-delay:-' +
      Math.random() * 7 +
      's';
    sky.append(star);
  }
  let index = 0;
  function select(i) {
    index = (i + cards.length) % cards.length;
    const card = cards[index];
    try {
      sessionStorage.setItem('ah-scene', String(index));
    } catch {
      /* Storage is optional. */
    }
    cards.forEach((c) => (c.parentNode.hidden = c === card));
    hero.querySelector('h1').textContent = card.textContent.trim();
    hero.querySelector('p').textContent = card.dataset.line;
    hero.querySelector('.counter b').textContent = '0' + (index + 1);
    hero.querySelector('.eyebrow span').textContent = index ? 'Seçili atmosfer' : 'Günün atmosferi';
    const art = hero.querySelector('.landscape');
    art.className = 'landscape ' + card.dataset.key;
    const placeholder = document.querySelector('.thumb .landscape');
    if (placeholder) placeholder.className = art.className;
    if (!reduced.matches) {
      art.animate(
        [
          { opacity: 0.45, transform: 'scale(1.055)' },
          { opacity: 1, transform: 'scale(1)' },
        ],
        { duration: 700, easing: 'ease-out' },
      );
      hero.querySelector('h1').animate(
        [
          { opacity: 0, transform: 'translateY(12px)' },
          { opacity: 1, transform: 'none' },
        ],
        350,
      );
    }
    if (hero.getBoundingClientRect().top < 0)
      hero.scrollIntoView({ behavior: reduced.matches ? 'instant' : 'smooth' });
  }
  try {
    const previous = Number(sessionStorage.getItem('ah-scene'));
    if (previous && cards[previous]) select(previous);
  } catch {
    /* Storage is optional. */
  }
  cards.forEach(
    (card, i) =>
      (card.onclick = () => {
        select(i);
        document.querySelector('#listen').focus({ preventScroll: true });
      }),
  );
  document.querySelector('#surprise').onclick = () =>
    select(index + 1 + Math.floor(Math.random() * (cards.length - 1)));
  document.querySelector('#forward').onclick = () => select(index + 1);
  document.querySelector('#back').onclick = () => select(index - 1);
  const expand = document.querySelector('#expand');
  expand.onclick = () => {
    const active = document.body.classList.toggle('focus');
    document.querySelector('#catalog').inert = document.querySelector('.top').inert = document.querySelector('#scenes').inert = active;
    expand.querySelector('use').setAttribute('href', active ? '#ic-shrink' : '#ic-expand');
    expand.setAttribute('aria-label', active ? 'Odak modundan çık' : 'Odak modunu aç');
  };
  document.addEventListener('keydown', (e) => {
    if (
      e.key === 'Escape' &&
      document.body.classList.contains('focus') &&
      !document.querySelector('dialog[open]')
    )
      expand.click();
  });
})();
