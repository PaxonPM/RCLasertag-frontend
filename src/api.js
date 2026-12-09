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
  logout: (token) =>
    request('/auth/logout', {
      method: 'POST',
      headers: { Authorization: `Bearer ${token}` },
    }),
};
