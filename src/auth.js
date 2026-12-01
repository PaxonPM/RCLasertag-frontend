// Den indloggede spiller gemmes i localStorage, så man forbliver logget ind
// ved refresh og på tværs af faner, indtil man logger ud.
const SESSION_KEY = 'session';

// { token, username, email } eller null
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
  } catch {
    // localStorage kan være slået fra - så varer login kun til siden skiftes
  }
}

export function clearSession() {
  try {
    localStorage.removeItem(SESSION_KEY);
  } catch {
    // ignoreres
  }
}

// Er det den indloggede spillers egen profil? Brugernavne er case-insensitive.
export function isMe(username) {
  const session = getSession();
  return !!session && !!username && session.username.toLowerCase() === username.toLowerCase();
}
