import { api } from './api.js';
import { config } from './config.js';

const metrics = ['score', 'matchesPlayed', 'wins', 'losses', 'winRate', 'hitsLanded'];

function isValidSnapshot(snapshot, username) {
  return typeof snapshot?.username === 'string'
    && snapshot.username.toLowerCase() === username.toLowerCase()
    && Number.isFinite(snapshot.savedAt)
    && metrics.every((key) => Number.isFinite(snapshot[key]) && snapshot[key] >= 0);
}

export async function loadPlayerStats(username) {
  const key = 'torquewars:player-stats:v1:' + JSON.stringify([
    config.apiBaseUrl, username.toLowerCase(),
  ]);
  let player;
  try {
    player = await api.getPlayer(username);
  } catch (error) {
    if (error.status === 404) {
      try {
        localStorage.removeItem(key);
      } catch {
        // Lageradgang er valgfri.
      }
    } else if (error.status === 0 || error.status >= 500) {
      try {
        const snapshot = JSON.parse(localStorage.getItem(key));
        if (isValidSnapshot(snapshot, username)) return { snapshot, cached: true };
      } catch {
        // Lageradgang er valgfri.
      }
    }
    throw error;
  }

  const snapshot = { username: player?.username, savedAt: Date.now() };
  for (const key of metrics) snapshot[key] = player?.[key];
  if (!isValidSnapshot(snapshot, username)) throw new Error('Ugyldig spillerstatistik');
  try {
    localStorage.setItem(key, JSON.stringify(snapshot));
  } catch {
    // Friske tal kan stadig vises, selvom browseren blokerer lagring.
  }
  return { snapshot, cached: false };
}
