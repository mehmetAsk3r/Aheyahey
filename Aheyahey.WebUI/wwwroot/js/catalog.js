(() => {
  const section = document.querySelector('#catalog');
  let active;
  async function load(url, focus) {
    active?.abort();
    const controller = new AbortController();
    active = controller;
    section.setAttribute('aria-busy', 'true');
    try {
      url.searchParams.set('fragment', 'true');
      const response = await fetch(url, { signal: controller.signal });
      if (!response.ok) throw Error();
      const page = new DOMParser().parseFromString(await response.text(), 'text/html');
      const body = page.querySelector('.catalog-body');
      if (!body) throw Error();
      if (controller.signal.aborted) return;
      section.replaceChildren(body);
      document.dispatchEvent(new Event('catalog:updated'));
      url = new URL(response.url);
      url.searchParams.delete('fragment');
      url.hash = 'catalog';
      history.replaceState(null, '', url);
      section.querySelector(focus)?.focus({ preventScroll: true });
      if (section.getBoundingClientRect().top < 0) section.scrollIntoView();
    } catch (e) {
      if (!controller.signal.aborted) {
        const warning = document.createElement('p');
        warning.setAttribute('role', 'alert');
        warning.textContent = 'Katalog güncellenemedi. Lütfen tekrar dene.';
        section.querySelector('[role=alert]')?.remove();
        section.prepend(warning);
      }
    } finally {
      if (active === controller) section.removeAttribute('aria-busy');
    }
  }
  function filter(form, focus) {
    const url = new URL('/', location.origin);
    url.search = new URLSearchParams(new FormData(form));
    load(url, focus);
  }
  section.addEventListener('change', (event) => {
    if (event.target.name === 'plan') filter(event.target.form, 'input:checked');
    if (event.target.name === 'sort') filter(event.target.form, 'select');
  });
  section.addEventListener('submit', (event) => {
    event.preventDefault();
    filter(event.target, 'input[type=search]');
  });
  section.addEventListener('click', (event) => {
    const link = event.target.closest('.catalog-pages a, .catalog-empty a');
    if (!link || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    load(new URL(link.href), 'h2');
  });
})();
