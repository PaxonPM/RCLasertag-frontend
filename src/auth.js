const SESSION_KEY = 'session';

export function getSession() {
  try {
    const session = JSON.parse(localStorage.getItem(SESSION_KEY));
    return session?.token ? session : null;
  } catch {
    return null;
  }
}

export function setSession({ token, username, email, isAdmin }) {
  try {
    localStorage.setItem(SESSION_KEY, JSON.stringify({ token, username, email, isAdmin: !!isAdmin }));
  } catch {}
}

export function clearSession() {
  try {
    localStorage.removeItem(SESSION_KEY);
  } catch {}
}

// Kaldes når API'en svarer 401 på et token. Sessionen skal fjernes først,
// ellers sender login-siden spilleren tilbage til profilen.
export function redirectToExpiredLogin() {
  clearSession();
  window.location.href = '/login?expired';
}

export function isMe(username) {
  const session = getSession();
  return !!session && !!username && session.username.toLowerCase() === username.toLowerCase();
}

// Er den indloggede spiller administrator? Bruges kun til at vise knapper -
// det er API'et der afgør, om et kald er tilladt.
export function isAdmin() {
  return !!getSession()?.isAdmin;
}
