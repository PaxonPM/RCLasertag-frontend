const SESSION_KEY = 'session';

export function getSession() {
  try {
    const session = JSON.parse(localStorage.getItem(SESSION_KEY));
    return session?.token ? session : null;
  } catch {
    return null;
  }
}

export function setSession({ token, username, email }) {
  try {
    localStorage.setItem(SESSION_KEY, JSON.stringify({ token, username, email }));
  } catch {}
}

export function clearSession() {
  try {
    localStorage.removeItem(SESSION_KEY);
  } catch {}
}

export function isMe(username) {
  const session = getSession();
  return !!session && !!username && session.username.toLowerCase() === username.toLowerCase();
}
