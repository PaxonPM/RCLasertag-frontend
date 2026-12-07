# RCLasertag-frontend

Vue 3 (ES-moduler via CDN) frontend til TorqueWars. Henter data fra RCLasertag-api.

## Sider
| URL | Side |
|---|---|
| `/` | Landing page |
| `/register` | Opret spiller |
| `/login` | Log ind (seed-spillere i API'en har adgangskoden `torque123`) |
| `/{brugernavn}` | Spillerprofil, fx `/magictouch` (på egen profil kan man skifte profilikon) |

## Struktur
```
index.html
src/
  App.js              Vue-appen, vælger side ud fra URL'en
  config.js           App-navn + API-adresse
  api.js              Alle kald til API'en
  avatars.js          De 8 faste profilikoner (SVG)
  auth.js             Den indloggede spiller (token i localStorage)
  router.js           URL -> side
  utils.js            Formatering
  components/         NavBar (inkl. log ind/ud), TruckIllustration, Avatar, AvatarPicker
  pages/              LandingPage, RegisterPage, LoginPage, ProfilePage
tools/spa-server.py   Webserver med fallback til index.html
SeleniumTest/         xUnit + Selenium end-to-end tests
```

## Kør lokalt
1. Start API'en (RCLasertag-api): `dotnet run --launch-profile http` → http://localhost:5187
2. Start frontenden i denne mappe:
   ```
   python tools/spa-server.py 8080
   ```
   Åbn http://localhost:8080

   Eller med VS Code Live Server (`.vscode/settings.json` sørger for fallback).

En almindelig statisk server (fx `python -m http.server`) virker ikke til profil-URL'er,
da `/magictouch` ikke er en fil. Serveren skal sende ukendte stier til `index.html`.

## Selenium-tests
Testene starter deres egen mock-API (`MockApiFixture`), så RCLasertag-api skal **ikke** køre.
Frontenden skal serveres på port 8080 (eller sæt `FRONTEND_BASE_URL`):

```
python tools/spa-server.py 8080
dotnet test SeleniumTest/SeleniumTest.csproj
```

Testene peger frontenden mod mock-API'en ved at sætte `apiBaseUrl` i `localStorage`,
som `src/config.js` læser.

## Dokumentation
- [US18 – Profilbilleder (8 ikoner), med fokus på XP](docs/US18-profilbilleder-XP.md)
