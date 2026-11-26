# RCLasertag-frontend

Vue 3 (CDN) frontend til TorqueWars. Henter data fra RCLasertag-api.

## Kør lokalt
1. Start API'en (i RCLasertag-api): `dotnet run` → http://localhost:5187
2. Start frontenden i denne mappe:

   ```
   npx serve -s .
   ```

   `-s` (single-page) sender alle ukendte URL'er til `index.html`,
   så fx `/magictouch` virker.

## URL'er
- `/` – opret spiller
- `/{brugernavn}` – spillerens profil

## API-adresse
Sættes øverst i `js/app.js` (`API_URL`).
