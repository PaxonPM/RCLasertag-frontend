const LOCAL_API = 'http://localhost:5187/api';
const AZURE_API = 'https://INDSÆT-API-ADRESSEN/api'; // TODO: adressen fra Azure, når API'en er publiceret

const isLocal = ['localhost', '127.0.0.1'].includes(window.location.hostname);

// Selenium-testene sætter apiBaseUrl i localStorage så de rammer mock-API'en
function readApiOverride() {
  try {
    return localStorage.getItem('apiBaseUrl');
  } catch {
    return null;
  }
}

export const config = {
  apiBaseUrl: readApiOverride() ?? (isLocal ? LOCAL_API : AZURE_API),
};
