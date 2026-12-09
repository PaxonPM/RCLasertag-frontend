import { config } from './config.js';

// Fejl fra API'en. status = 0 betyder at API'en ikke kunne nås.
export class ApiError extends Error {
  constructor(status, data) {
    super(`API-fejl (${status})`);
    this.status = status;
    this.data = data;
  }
}

async function request(path, options = {}) {
  let response;
  try {
    response = await fetch(`${config.apiBaseUrl}${path}`, options);
  } catch {
    throw new ApiError(0, null);
  }

  const contentType = response.headers.get('content-type') ?? '';
  const data = contentType.includes('json') ? await response.json() : await response.text();

  if (!response.ok) throw new ApiError(response.status, data);
  return data;
}

export const api = {
  getLeaderboard: () => request('/leaderboard'),
  getPlayers: () => request('/players'),
  getPlayer: (username) => request(`/players/${encodeURIComponent(username)}`),
  getTrucks: () => request('/trucks'),
  // De 8 ikoner man kan vælge imellem, fx ["flame", "bolt", ...]
  getAvatars: () => request('/avatars'),
  // Tilfældig joke til forsiden: { joke }. API'en henter den fra API Ninjas.
  getJoke: () => request('/jokes'),
  registerPlayer: (player) =>
    request('/players', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(player),
    }),
  createMatch: (inviterUsername, opponentUsername) =>
    request('/matches', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ inviterUsername, opponentUsername }),
    }),
  getMatch: (id) => request(`/matches/${id}`),
  changeUsername: (username, newUsername, currentPassword) =>
    request(`/players/${encodeURIComponent(username)}/username`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ newUsername, currentPassword }),
    }),
  changePassword: (username, currentPassword, newPassword) =>
    request(`/players/${encodeURIComponent(username)}/password`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ currentPassword, newPassword }),
    }),
  // Svarer { token, username, email }, eller 401 ved forkert brugernavn/adgangskode
  login: (username, password) =>
    request('/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password }),
    }),
  // Skifter eget ikon. Svarer den opdaterede profil, 401 uden login, 403 på andres profil
  setAvatar: (username, token, avatar) =>
    request(`/players/${encodeURIComponent(username)}/avatar`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
      body: JSON.stringify({ avatar }),
    }),
      // Administrator fjerner en spiller. 204 ved succes, 401 uden login, 403 hvis man ikke er administrator
  removePlayer: (username, token) =>
    request(`/players/${encodeURIComponent(username)}`, {
      method: 'DELETE',
      headers: { Authorization: `Bearer ${token}` },
    }),
  logout: (token) =>
    request('/auth/logout', {
      method: 'POST',
      headers: { Authorization: `Bearer ${token}` },
    }),
};

// Oversætter en ApiError til beskeder i en formular.
// fields = feltnavne i lowercase, fx ['username', 'password'].
// Returnerer { errors: { felt: besked }, error: generel besked }
export function toFormErrors(e, fields) {
  const errors = {};
  let error = '';
  const data = e.data;

  if (e.status === 0) {
    error = "Kunne ikke kontakte API'en";
  }
  // 400 fra [ApiController]-validering: { errors: { Username: ["..."] } }
  else if (data?.errors) {
    for (const [key, messages] of Object.entries(data.errors)) {
      const field = key.toLowerCase().replace(/^\$\.?/, '');
      if (fields.includes(field)) errors[field] = messages[0];
      else error = messages[0];
    }
  }
  // 401 / 409 / 400 med en tekstbesked, fx "Forkert password"
  else if (typeof data === 'string' && data.length > 0) {
    error = data;
  } else {
    error = 'Noget gik galt. Prøv igen.';
  }

  return { errors, error };
}
