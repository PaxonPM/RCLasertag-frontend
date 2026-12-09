# Ændringer – US14 (jokes på forsiden)

Forsiden viser nu en tilfældig joke ved hvert besøg. Jokes kommer fra API Ninjas, men kaldet går gennem vores egen API, så API-nøglen ikke kan ses i browseren. **Begge repos er ændret.**

## RCLasertag-api
- **Nyt endpoint `GET /api/jokes`:** svarer `{ "joke": "..." }`, eller `503` hvis API Ninjas ikke kan levere en joke.
- **`JokeService`:** kalder `https://api.api-ninjas.com/v1/jokes` med headeren `X-Api-Key`.
- **Nøgle:** står i `appsettings.json` under `ApiNinjas:ApiKey`. Lige nu er det pladsholderen `MOCK_API_KEY`, som skal skiftes ud med en rigtig nøgle.
- **Tests:** `JokesControllerTests` bruger en fake service, så testene ikke går på nettet.
- **`RCLasertag-api.http`:** eksempel på `GET /api/jokes`.

## RCLasertag-frontend
- **Forsiden:** et "JOKE OF THE DAY"-kort under teksten. Hvis jokes ikke kan hentes, vises kortet bare ikke.
- **Selenium:** mock-API'en har `/api/jokes`, og den nye test `LandingPage_ShowsRandomJokeFromApi` er tilføjet.

---

# Ændringer – US5 (log ind) og US6 (log ud)

Spillere kan nu logge ind på deres spillerprofil og logge ud igen.
API'en havde hverken adgangskode eller login, så **begge repos er ændret** og skal merges sammen.

## RCLasertag-api

- **Adgangskode ved oprettelse:** man skal nu vælge en adgangskode på mindst 6 tegn, når man opretter en spiller. Den gemmes kun som hash, aldrig i klartekst.
- **Log ind og log ud:**
  - `POST /api/auth/login` sender en token tilbage sammen med brugernavn og email.
  - `POST /api/auth/logout` fjerner tokenen igen.
  - Aktive logins ligger i hukommelsen, ligesom spillerne.
- **Testbrugere:** de eksisterende testspillere (fx `frederik`) har adgangskoden `torque123`.
- **`login` er reserveret** som brugernavn, så ingen spiller kan få en profil-URL, der rammer login-siden.
- **Tests:** nye xUnit-tests for login, log ud, sessioner og tjek af adgangskode. De eksisterende tests er opdateret til, at man nu skal angive en adgangskode.
- **`RCLasertag-api.http`:** har fået eksempler på login og log ud.

## RCLasertag-frontend

- **Ny login-side på `/login`:** den ligner registreringssiden og viser en fejlbesked ved forkert brugernavn eller adgangskode.
- **Topbaren:** viser **LOG IND** og **REGISTER**, når man er logget ud. Når man er logget ind, viser den **MIN PROFIL** og **LOG UD**.
- **Egen profil:** man kan se et "DIN PROFIL"-mærke og sin email. Andre spillere ser stadig kun den offentlige profil.
- **Registrering:** har fået et felt til adgangskode, og man bliver logget ind automatisk efter oprettelse.
- **Husker login:** man forbliver logget ind, når siden genindlæses, indtil man logger ud.
- **Design:** bruger kun farver og komponenter, der allerede findes i `style.css`. Der er tilføjet én ny knapstil til den mørke topbar.
- **Selenium-tests:** mock-API'en understøtter login og log ud, og der er nye tests for log ind, forkert adgangskode, at man forbliver logget ind og log ud.
  - Den gamle test `LandingPage_HasNoLoginOrLogout` er erstattet, fordi den strider mod US5/US6.
- **README:** opdateret med `/login` og testadgangskoden.

## Status

- API: alle 36 xUnit-tests består.
- Frontend: alle 17 Selenium-tests består.
