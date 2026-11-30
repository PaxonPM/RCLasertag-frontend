// Simpel "router" baseret på URL'en:
//   /           -> landing page
//   /register   -> registrering
//   /match      -> opret kamp
//   /match/{id} -> live kamp
//   /{navn}     -> spillerprofil
export function getRoute() {
  const path = decodeURIComponent(window.location.pathname.replace(/^\/+|\/+$/g, ''));

  const matchLive = path.match(/^match\/(\d+)$/i);
  if (matchLive) return { page: 'matchLive', matchId: Number(matchLive[1]) };

  switch (path.toLowerCase()) {
    case '':
    case 'index.html':
      return { page: 'landing' };
    case 'register':
      return { page: 'register' };
    case 'match':
      return { page: 'matchCreate' };
    default:
      return { page: 'profile', username: path };
  }
}
