const API_URL = 'https://rclasertag-api-pm1313-anbmfvbfh7cvdgd5.austriaeast-01.azurewebsites.net/api';

// Selenium-testene sætter apiBaseUrl i localStorage så de rammer mock-API'en
function readApiOverride() {
  try {
    return localStorage.getItem('apiBaseUrl');
  } catch {
    return null;
  }
}

export const config = {
  apiBaseUrl: readApiOverride() ?? API_URL,
};
