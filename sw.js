/* Cache do jogo: texturas/audios (nomes imutaveis) cache-first;
   html/js/css/dados stale-while-revalidate p/ atualizacao chegar. */
const CACHE = 'caboclo-v8';
self.addEventListener('install', e => { self.skipWaiting(); });
self.addEventListener('activate', e => {
  e.waitUntil(caches.keys().then(keys => Promise.all(
    keys.filter(k => k !== CACHE).map(k => caches.delete(k))))
    .then(() => self.clients.claim()));
});
self.addEventListener('fetch', e => {
  if (e.request.method !== 'GET') return;
  const url = new URL(e.request.url);
  if (url.origin !== location.origin) return;
  const imutavel = /\.(webp|png|mp3|ttf)$/.test(url.pathname);
  e.respondWith(caches.open(CACHE).then(async cache => {
    const cached = await cache.match(e.request);
    const rede = fetch(e.request).then(resp => {
      if (resp && resp.ok) cache.put(e.request, resp.clone());
      return resp;
    }).catch(() => cached);
    if (imutavel && cached) return cached;
    return rede; // codigo/dados: rede primeiro, cache so offline
  }));
});
