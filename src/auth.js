// Den indloggede spiller gemmes i localStorage, så man forbliver logget ind
// ved refresh og på tværs af faner, indtil man logger ud.
const SESSION_KEY = 'session';

// { token, username, email, isAdmin } eller null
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
  } catch {
    // localStorage kan være slået fra - så varer login kun til siden skiftes
  }
}

export function setSession({ token, username, email, isAdmin }) {
  try {
    localStorage.setItem(SESSION_KEY, JSON.stringify({ token, username, email, isAdmin: !!isAdmin }));
  } catch {
    // localStorage kan være slået fra - så varer login kun til siden skiftes
  }
}
   

// Er det den indloggede spillers egen profil? Brugernavne er case-insensitive.
export function isMe(username) {
  const session = getSession();
  return !!session && !!username && session.username.toLowerCase() === username.toLowerCase();
}


// Er den indloggede spiller administrator? Bruges kun til at vise knapper -
// det er API'et der afgør, om et kald er tilladt.
export function isAdmin() {
  return !!getSession()?.isAdmin;
}