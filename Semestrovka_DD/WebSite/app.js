(() => {
  const input = document.querySelector('#hero-search');
  const result = document.querySelector('#hero-results');
  if (!input || !result) return;
  let timer;
  input.addEventListener('input', () => {
    clearTimeout(timer);
    timer = setTimeout(async () => {
      try {
        const response = await fetch(`/api/heroes?q=${encodeURIComponent(input.value)}`);
        if (!response.ok) throw new Error('Не удалось загрузить персонажей');
        const heroes = await response.json();
        result.replaceChildren();
        if (!heroes.length) { result.textContent = 'Ничего не найдено.'; return; }
        for (const hero of heroes) {
          const card = document.createElement('article'); card.className = 'parch';
          const title = document.createElement('h2'); title.textContent = hero.name;
          const klass = document.createElement('p'); klass.className = 'class'; klass.textContent = hero.dogClass;
          const desc = document.createElement('p'); desc.textContent = hero.description;
          card.append(title, klass, desc); result.append(card);
        }
      } catch (error) { result.textContent = error.message; }
    }, 180);
  });
})();
