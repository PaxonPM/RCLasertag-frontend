// Et løst % (fx /100%) kan ikke afkodes. Så bruges stien, som den er.
function decodePath(path) {
  try {
    return decodeURIComponent(path);
  } catch {
    return path;
  }
}

export function getRoute() {
  const path = decodePath(window.location.pathname.replace(/^\/+|\/+$/g, ''));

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
    case 'match':
      return { page: 'matchCreate' };
    default:
      return { page: 'profile', username: path };
  }
}
