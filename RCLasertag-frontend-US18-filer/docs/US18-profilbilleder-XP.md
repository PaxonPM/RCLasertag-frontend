# US18 – Profilbilleder (ikon-vælger): dokumentation med fokus på XP

Denne fil beskriver, hvad der blev lavet i **begge repos** (`RCLasertag-api` og `RCLasertag-frontend`), og – vigtigst – **hvordan Extreme Programming (XP) blev brugt** undervejs.

> **Kort fortalt:** En spiller vælger sit profilbillede blandt **8 faste ikoner**, ligesom profilerne på Netflix. Man kan ikke uploade egne billeder. Ikonet vælges ved oprettelse og kan skiftes på sin egen profil. Det vises på profilen og på leaderboardet.

---

## 1. Brugerhistorie og acceptkriterier (Planning Game)

XP starter med en lille, tydelig brugerhistorie, som kunden kan godkende. Kunden er her dig, og din reference ("ligesom Netflix, 8 ikoner, ikke upload") blev brugt som **systemmetafor**.

**Som** spiller **vil jeg** vælge et profilikon blandt 8 faste ikoner **så** min profil får et ansigt – uden at skulle uploade et billede.

| # | Acceptkriterium | Dækket af |
|---|---|---|
| 1 | Der kan vælges mellem præcis 8 ikoner | API: `GetAll_ReturnsExactlyEightDistinctAvatars` · Selenium: `RegisterPage_ShowsExactlyEightAvatarOptions` |
| 2 | Der er ingen upload | Selenium: `RegisterPage_HasNoUploadField` · API afviser alt uden for de 8 id'er |
| 3 | Man kan vælge ikon ved oprettelse (første er forvalgt) | API: `Register_WithAvatar_StoresChosenAvatar`, `Register_WithoutAvatar_GetsDefaultAvatar` · Selenium: `RegisterPage_PreselectsFirstAvatar`, `Register_WithChosenAvatar_ShowsItOnProfile` |
| 4 | Ikonet vises på profilen og på leaderboardet | Selenium: `Profile_ShowsPlayersAvatar`, `Leaderboard_ShowsAnAvatarForEveryPlayer` |
| 5 | Man kan skifte sit eget ikon, og det huskes | API: `SetAvatar_OwnProfile_…` · Selenium: `OwnProfile_CanChangeAvatar`, `OwnProfile_ChangedAvatarSurvivesRefresh` |
| 6 | Man kan **kun** skifte sit eget ikon | API: `SetAvatar_NotLoggedIn_ReturnsUnauthorized`, `SetAvatar_OtherPlayersProfile_ReturnsForbidden…` · Selenium: `OtherPlayersProfile_HasNoChangeAvatarButton`, `LoggedOut_ProfileHasNoChangeAvatarButton` |

Historien er delt i små opgaver (se afsnit 3), så hver opgave kan gøres færdig, testes og committes for sig.

---

## 2. Hvordan hver XP-praksis blev brugt

| XP-praksis | Hvad der konkret blev gjort | Bevis |
|---|---|---|
| **Test-first (TDD)** | Ved hver ny adfærd blev testen skrevet *før* koden. I API'et ligger testen og koden i samme commit. I frontenden blev **alle** Selenium-tests og mock-API'et committet først, før der fandtes en linje UI-kode. | Frontend-commit `Test first: Selenium tests and mock API…` kommer før alle implementeringscommits. 17 nye API-testmetoder og 12 nye Selenium-tests. |
| **Små releases / små skridt** | 9 små commits i alt (5 API + 4 frontend). Hver commit er én sammenhængende ændring med en forklarende besked. API'et blev gjort færdigt først, så frontenden havde noget rigtigt at tale med. | `git log` i begge repos. |
| **Simpelt design (YAGNI)** | Der blev kun bygget det, historien kræver: ikoner er **id'er** (fx `"bolt"`), ikke billedfiler. Ingen upload, ingen ny database-tabel, ingen nye biblioteker, ingen ekstra router. Et klik på et ikon gemmer det med det samme (ingen "gem"-knap). | `Player.AvailableAvatars` (8 strenge) + `src/avatars.js` (8 SVG'er). |
| **Refaktorering** | Da det nye endpoint skulle læse `Authorization: Bearer …`, blev den eksisterende kode i `AuthController.Logout` **trukket ud** i `BearerToken.Parse`, i stedet for at kopiere den. Ren oprydning, adfærden er uændret, og den fik sin egen commit. | API-commit `Refactor: extract BearerToken.Parse…` + `BearerTokenTests`. |
| **Kontinuerlig integration** | Begge repos har en CI-workflow, der bygger og kører tests. Arbejdet er lagt, så hver commit er lille nok til at bygge og teste for sig (undtagen den første frontend-commit, som med vilje er "rød": testene beskriver UI, der endnu ikke findes), og så mock-API'et i frontenden er en tro kopi af det rigtige API. | `.github/workflows/ci.yml` i begge repos. |
| **Kodestandard og fælles ejerskab** | Eksisterende mønstre blev fulgt: Controller → Repository → DTO i API'et, `data-testid` til Selenium, små Vue-komponenter, danske kommentarer og fejlbeskeder, og samme grennavne som holdet allerede havde reserveret (`13-api-us18-profil-billede`, `12-frontend-us18-profil-billede`). Ikon-endpointet efterligner `GET /api/trucks`. Så alle på holdet kan læse og rette koden. | Diff'en ændrer kun det nødvendige. `PlayersController` fik ingen ny afhængighed. |
| **Parprogrammering** | Her var arbejdet "par" mellem dig (kunden/navigatør) og mig (driver). Det er ikke fuld XP-parprogrammering, men du kan **review'e hver lille commit** – derfor er de små. Anbefaling: lad en teammakker læse PR'erne, før de merges. | Små, læsbare commits. |
| **Kunden er til stede** | Kravene kom fra dig. Jeg stillede ikke spørgsmål undervejs, så de valg, jeg selv traf, står samlet i afsnit 4, så du kan godkende eller afvise dem. | Afsnit 4. |
| **Bæredygtigt tempo** | Små skridt og en grøn testsuite pr. skridt giver et roligt tempo uden "big bang"-merge til sidst. | – |

**XP-værdierne i praksis:** *Enkelhed* (ids i stedet for billedhåndtering), *feedback* (tests først, små commits), *kommunikation* (denne fil + commit-beskeder), *mod* (refaktorering af eksisterende auth-kode, støttet af de eksisterende logout-tests) og *respekt* (eksisterende konventioner og andres grene bevares).

---

## 3. Hvad der blev lavet – skridt for skridt

### RCLasertag-api (gren `13-api-us18-profil-billede`, 5 commits)

| Skridt | Test først | Ændring |
|---|---|---|
| 1. De 8 ikoner | `AvatarsControllerTests` (præcis 8, alle forskellige) | `Player.AvailableAvatars`, `GET /api/avatars` |
| 2. Spiller har et ikon | `PlayerTests`, `PlayersControllerTests`, `PlayersRepositoryTests` | `Player.Avatar` (standard = første), `PlayerProfileDto.Avatar`, seed-spillere fordelt på alle ikoner |
| 3. Vælg ved oprettelse | 3 tests i `PlayersControllerTests` (valgt gemmes, mangler → standard, ukendt → 400) | `RegisterPlayerDto.Avatar` (valgfri), validering i `PlayersController` |
| 4. Refaktorering | `BearerTokenTests` | `BearerToken.Parse`, brugt af `AuthController` |
| 5. Skift eget ikon | 7 tests i `AvatarsControllerTests` + 2 i `PlayersRepositoryTests` | `PUT /api/players/{username}/avatar`, `SetAvatarDto`, `IPlayersRepository.SetAvatar` |

**Nye endpoints**

| Metode og sti | Beskrivelse | Svar |
|---|---|---|
| `GET /api/avatars` | De 8 ikon-id'er | `["flame","bolt","skull","crown","wrench","target","tire","cactus"]` |
| `PUT /api/players/{username}/avatar` | Skift eget ikon. Header `Authorization: Bearer <token>`, body `{ "avatar": "bolt" }` | `200` + opdateret profil · `401` ikke logget ind · `403` andres profil · `400` ukendt ikon |
| `POST /api/players` | Tager nu et valgfrit felt `avatar` | `201` · `400` ved ukendt ikon |

Profil-svar (`GET /api/players/{username}`, leaderboard) indeholder nu feltet `avatar`.

### RCLasertag-frontend (gren `12-frontend-us18-profil-billede`, 4 commits)

| Skridt | Ændring |
|---|---|
| 1. Test først | `SeleniumTest/MockApiFixture.cs` opfører sig som det nye API (ikoner, login-tokens, `PUT` med 401/403/400). `SeleniumTest/AvatarTests.cs` har 12 tests. |
| 2. Vælger + oprettelse | `src/avatars.js` (8 faste SVG-ikoner), `components/Avatar.js`, `components/AvatarPicker.js` (gitter som Netflix, valgt ikon får orange ring, tastaturvenligt med `role="radiogroup"`), `api.js`, `style.css`, `RegisterPage.js` |
| 3. Profil | `ProfilePage.js`: stort ikon, **SKIFT IKON** kun på egen profil, klik gemmer med det samme, fejlbesked ved udløbet login |
| 4. Leaderboard | `LeaderboardPage.js`: lille ikon ved hvert spillernavn |

---

## 4. Beslutninger jeg traf (bedes godkendt af kunden)

1. **Hvilke 8 ikoner:** Flamme, Lyn, Kranie, Krone, Skruenøgle, Sigtekorn, Dæk, Kaktus (passer til trucks, laser og ørken). Nemt at bytte: ret `Player.AvailableAvatars` i API'et og `src/avatars.js` i frontenden.
2. **Ikon vælges allerede ved oprettelse** og kan skiftes bagefter på egen profil.
3. **Første ikon er forvalgt**, så man altid kan se, at der er valgt noget (som Netflix).
4. **Et klik gemmer med det samme** i stedet for "vælg + gem". Det er det simpleste; skal der være en bekræftelse, er det en lille tilføjelse.
5. **Ikonet vises også på leaderboardet** (lille). Det er ikke nævnt i opgaven, men giver mening for en profilbillede-funktion og er nemt at fjerne.
6. **Gamle spillere** får et ikon via seed-data (fordelt på alle 8). Spillere uden gyldigt ikon (fx fra en fremtidig database) får standardikonet i frontenden.
7. **Lagring:** som resten af API'et ligger spillerne i hukommelsen, så et valgt ikon nulstilles, når API'et genstartes. Det skal ændres sammen med resten, når der kommer en database.

---

## 5. Hvad der er kørt – og hvad der *ikke* er

Det her er vigtigt at vide, før der merges:

| | Status |
|---|---|
| API xUnit-tests (de eksisterende + 17 nye) | **Ikke kørt.** Mit arbejdsmiljø havde ikke .NET SDK, og der var ingen adgang til at installere det. Koden er skrevet nøje efter de eksisterende mønstre, men er ikke kompileret. |
| Selenium-tests (de eksisterende + 12 nye) | **Ikke kørt**, samme årsag. |
| Frontend i browser | **Ikke kørt som helhed.** Vue hentes fra et CDN, som ikke kunne nås herfra. |
| Frontend-syntaks (alle moduler) | Kørt: ingen fejl. |
| Ikon-id'er i frontend = ikon-id'er i API | Kørt: samme 8 id'er. |
| SVG-ikonerne | Kørt: velformet XML. De 8 ikoner, vælgeren (desktop og mobil), profilhovedet og leaderboard-rækkerne er renderet i Chrome med den rigtige `style.css` og kontrolleret visuelt. |
| Template-tags i alle komponenter | Kørt: balancerede. |

**Før merge – kør dette (som CI også gør):**

```
# API
cd RCLasertag-api
dotnet test RCLasertag-api.slnx

# Frontend
cd RCLasertag-frontend
python tools/spa-server.py 8080 &
dotnet test SeleniumTest/SeleniumTest.csproj
```

Hvis noget fejler, så er det mest sandsynligt en lille slåfejl eller en Selenium-timing, som er hurtig at rette. Netop derfor er commits små. Brug `git log` og `git bisect` til at finde skridtet.

**Rækkefølge ved merge:** API (`13-api-us18-profil-billede`) først, derefter frontend (`12-frontend-us18-profil-billede`). Frontenden kan også køre mod det gamle API, da ikon-vælgeren simpelthen ikke vises på registreringssiden, hvis `/api/avatars` ikke findes – men profilen og leaderboardet viser da standardikonet.

---

## 6. Retrospektiv og næste skridt

**Gik godt:** Små commits, tests først og genbrug af eksisterende mønstre gjorde ændringen overskuelig (ca. 350 linjer i API'et, 500 i frontenden, de fleste af dem tests).

**Kunne forbedres:**
- Kør hele suiten lokalt/CI for at få rigtig feedback (se afsnit 5). Det er XP's vigtigste løkke, og den mangler her.
- Overvej et par JavaScript-enhedstests (fx for `avatars.js`), så ikon-listen i frontenden automatisk sammenlignes med API'ets.
- Vis spillerens ikon i topbaren ved siden af **MIN PROFIL** (kræver, at `LoginResponseDto` også sender ikonet).
- Når der er en database: gem `Avatar` som kolonne og skriv en migrering, der giver eksisterende spillere standardikonet.
