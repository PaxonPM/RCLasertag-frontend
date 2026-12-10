// Selenium-testene sætter apiBaseUrl i localStorage så de rammer mock-API'en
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
