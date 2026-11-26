// Simpel "router" baseret på URL'en:
//   /           -> landing page
//   /register   -> registrering
//   /{navn}     -> spillerprofil
export function getRoute() {
  const path = decodeURIComponent(window.location.pathname.replace(/^\/+|\/+$/g, ''));

  switch (path.toLowerCase()) {
    case '':
    case 'index.html':
      return { page: 'landing' };
    case 'register':
      return { page: 'register' };
    default:
      return { page: 'profile', username: path };
  }
}
