// Simpel "router" baseret på URL'en:
//   /           -> landing page
//   /register   -> registrering
//   /login      -> log ind
//   /leaderboard -> leaderboard
//   /statistics.html?username={navn} -> spillerstatistik
//   /match       -> opret kamp
//   /match/{id}  -> live kamp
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
    case 'login':
      return { page: 'login' };
    case 'leaderboard':
      return { page: 'leaderboard' };
    case 'statistics.html':
      return {
        page: 'statistics',
        username: new URLSearchParams(window.location.search).get('username') ?? '',
      };
    case 'match':
      return { page: 'matchCreate' };
    default:
      return { page: 'profile', username: path };
  }
}
