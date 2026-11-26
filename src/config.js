// API-adressen kan overskrives via localStorage (bruges af Selenium-testene,
// som peger frontenden mod en mock-API). Normalt bruges standardværdien.
function readApiOverride() {
  try {
    return localStorage.getItem('apiBaseUrl');
  } catch {
    return null;
  }
}

export const config = {
  appName: 'TorqueWars',
  apiBaseUrl: readApiOverride() ?? 'http://localhost:5187/api',
};
