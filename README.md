# Otto Odder – GenbrugsByen

Otto Odder er en browserbaseret udstillingsløsning udviklet til Økolariets touchskærm. Gæster kan lære om genbrug og affald gennem informationssider, et interaktivt affaldshierarki og quiz. Medarbejdere kan administrere indholdet gennem en separat administrationsside.

Projektet indeholder gæstegrænsefladen, administrationen og services til indhold, login og statistik. Docker Compose bruges til at køre hele løsningen lokalt med dens databaser og beskedinfrastruktur.

## Funktioner

**For gæster:**

- Læs informationssider med tekst og billeder.
- Udforsk affaldshierarkiets trin og eksempler.
- Vælg sværhedsgrad og spil en aktiv quiz med svarfeedback og faktatekst.
- Se quizresultatet og ugens scoreboard. Gæster i top 10 kan tilføje et kaldenavn.

**For medarbejdere:**

- Log ind via `/admin/login`.
- Opret, rediger og slet quiz, og vælg, om de er synlige for gæster.
- Administrer informationssider med billed-URL og eventuel tilknytning til en quiz.
- Opret og rediger affaldshierarkier og deres trin, så indholdet kan tilpasses udstillingen.

Ugens scoreboard viser resultater for den aktuelle kalenderuge fra mandag kl. 00.00 i dansk tid. Tidligere resultater slettes ikke ved ugeskiftet; de indgår blot ikke i den nye uges visning. Statistikgennemsnittet beregnes derimod over de seneste syv døgn.

## Teknisk overblik

Løsningen bruger .NET 10, Blazor med Interactive Server, ASP.NET Core Web API, Entity Framework Core og SQL Server.

| Del | Ansvar |
| --- | --- |
| `OttoOdder.Web` / `blazor` | Gæstegrænseflade og administration. UI-interaktion håndteres på serveren gennem SignalR. |
| `OttoOdder.ContentService` / `contentservice` | Quizindhold, quizforløb, informationssider og affaldshierarkier. |
| `OttoOdder.AuthService` / `authservice` | Medarbejderlogin, passwordkontrol og udstedelse af JWT-access-tokens. |
| `OttoOdder.StatisticService` / `statisticsservice` | Gemte quizresultater, gennemsnit og ugens scoreboard. |
| Dapr og Redis | Asynkron kommunikation om gennemførte quiz. |
| Watchtower | Kontrol og opdatering af udvalgte Docker-images fra GitHub Container Registry (GHCR). |

Blazor kalder API'erne over HTTP inde i Docker-netværket. Når en quiz afsluttes, publicerer ContentService et `QuizCompletedEvent` gennem sin Dapr-sidecar til Redis. StatisticsServices sidecar abonnerer på `quiz-completed` og videresender beskeden til StatisticsService, som gemmer resultatet.

Compose definerer 11 containere: fire applikationer, tre SQL Server-databaser, Redis, to Dapr-sidecars og Watchtower. Hver backend-service har sin egen database. Sidecars har egne adresser på Compose-netværket og deler ikke applikationscontainernes netværksnamespace.

| Mappe eller fil | Indhold |
| --- | --- |
| `src/` | De fire applikationsprojekter. Backend-projekterne er opdelt i Domain, Application, Infrastructure og API. |
| `tests/` | Automatiserede tests. |
| `dapr/components/` | Dapr-komponent til Redis i Docker. |
| `dapr/components-local/` | Dapr-komponent til lokal udvikling uden for applikationscontainerne. |
| `compose.yaml` | Services, netværksopsætning, miljøvariabler og volumes. |
| `.github/workflows/ci.yml` | Build, test og publicering af applikationsimages. |

## Lokal opsætning med Docker

Guiden bruger Windows og PowerShell. Kør kommandoerne fra projektets rodmappe, hvor `compose.yaml` ligger. Projektnavnet `okolariet-spil` bruges eksplicit i kommandoerne, så de rammer samme Compose-projekt.

### 1. Forudsætninger og hentning af projektet

- Git.
- Docker Desktop med Linux-containere, startet på computeren.
- .NET 10 SDK til at oprette det lokale HTTPS-certifikat. SDK'et bruges også ved udvikling og test uden for Docker.
- En GitHub-konto med læseadgang til projektets packages i GHCR.

SQL Server og Redis køres i Docker og skal ikke installeres separat til denne opsætning. Dapr CLI er heller ikke nødvendigt, når hele systemet køres med Compose.

Hvis du ikke allerede har projektet:

```powershell
git clone https://github.com/akhelyesa/okolariet-spil.git
cd okolariet-spil
```

Har du allerede en arbejdskopi, skal du bruge dens projektmappe. Opret ikke et ekstra klon for at genstarte systemet.

### 2. Opret lokal konfiguration

Opret filen `.env` ved siden af `compose.yaml`. Navnet skal være præcis `.env`, ikke `env` eller `.env.txt`.

Indsæt følgende og erstat alle pladsholdere. JWT-nøgle og GHCR-token oprettes i de næste trin.

```dotenv
AUTH_DB_PASSWORD='DIN_AUTH_DATABASEADGANGSKODE'
CONTENT_DB_PASSWORD='DIN_CONTENT_DATABASEADGANGSKODE'
STATISTICS_DB_PASSWORD='DIN_STATISTICS_DATABASEADGANGSKODE'

ADMIN_USERNAME=admin
ADMIN_PASSWORD='DIN_ADMIN_ADGANGSKODE'

GHCR_USERNAME=dit-github-brugernavn
GHCR_TOKEN='DIN_GITHUB_TOKEN'

JWT_KEY='DIN_GENEREREDE_JWT_NØGLE'
CERT_PASSWORD='DIN_CERTIFIKATADGANGSKODE'
```

De tre databaseadgangskoder bruges til hver sin SQL Server-instans. `ADMIN_USERNAME` og `ADMIN_PASSWORD` er til login i applikationen; `CERT_PASSWORD` beskytter HTTPS-certifikatet.

Brug forskellige, lange adgangskoder. Brug mindst 16 tegn med store og små bogstaver, tal og specialtegn til databaseadgangskoderne. Undgå semikolon og anførselstegn inde i dem, da de indsættes i forbindelsesstrenge. Brug ikke mellemrum omkring `=`. De enkelte anførselstegn i eksemplet beskytter blandt andet `$` mod variabeludvidelse.

`.env` og `certs/` er udelukket fra Git. Del ikke disse filer eller output, som viser deres hemmeligheder.

### 3. Generér JWT-nøglen

Kør:

```powershell
$bytes = New-Object byte[] 32
$random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$random.GetBytes($bytes)
$random.Dispose()
[Convert]::ToBase64String($bytes)
```

Kopiér hele resultatet til `JWT_KEY` i `.env`, inklusive eventuelle `=` til sidst. Nøglen bruges til at signere og validere tokens; den er ikke selv et access-token.

Hvert gruppemedlem kan bruge sin egen nøgle. Compose sender samme lokale nøgle til AuthService og ContentService.

### 4. Opret HTTPS-certifikatet

Kør én gang på din computer fra projektmappen:

```powershell
New-Item -ItemType Directory -Force -Path certs
dotnet dev-certs https -ep ./certs/aspnetapp.pfx -p 'DIN_CERTIFIKATADGANGSKODE'
dotnet dev-certs https --trust
```

Adgangskoden efter `-p` skal være den samme som `CERT_PASSWORD` i `.env`. Godkend Windows-dialogen om tillid til udviklingscertifikatet, hvis den vises.

Certifikatet monteres i applikationscontainerne. Det skal derfor findes, også hvis du vælger at åbne den lokale HTTP-adresse. Certifikatet er til lokal udvikling på `localhost`.

### 5. Giv Docker og Watchtower adgang til GHCR

Opret et **personal access token (classic)** i GitHub under **Settings → Developer settings → Personal access tokens → Tokens (classic)** med rettigheden **`read:packages`**. Indsæt tokenet som `GHCR_TOKEN` og dit GitHub-brugernavn som `GHCR_USERNAME` i `.env`.

Tokenet giver kun adgang til packages, som din GitHub-konto allerede må læse. Watchtower bruger oplysningerne fra `.env`.

Log også Docker ind, så du selv kan hente images fra terminalen:

```powershell
docker login ghcr.io -u DIT_GITHUB_BRUGERNAVN
```

Indsæt GHCR-tokenet ved adgangskodeprompten, ikke din almindelige GitHub-adgangskode.

### 6. Hent og start systemet

Kontrollér konfigurationen uden at udskrive hemmeligheder:

```powershell
docker compose -p okolariet-spil config --quiet
```

Hvis den lykkes, hent images og start systemet:

```powershell
docker compose -p okolariet-spil pull
docker compose -p okolariet-spil up -d --no-build
docker compose -p okolariet-spil ps -a
```

Denne metode bruger de publicerede applikationsimages fra GHCR. Ændringer i din lokale kildekode kommer ikke med, før du selv bygger images eller ændringerne publiceres fra `main`.

Ved første opstart starter databaserne, og API'erne anvender EF Core-migrationerne. AuthService opretter administratorbrugeren, hvis den ikke allerede findes. Redis, Dapr-sidecars og Blazor indgår i det samlede system, og Watchtower kontrollerer efter imageopdateringer.

I Compose er miljøet `Development`, og `Database__ApplyMigrations` er `true`. Det er denne konfiguration, der aktiverer migrationer ved opstart. Første opstart kan tage længere tid end efterfølgende opstarter.

## Brug systemet

Åbn **[startskærmen](https://localhost:5482/)** i browseren. Den lokale HTTP-adresse er også tilgængelig på [http://localhost:5082/](http://localhost:5082/).

### Første indhold og medarbejderlogin

1. Åbn [administrationslogin](https://localhost:5482/admin/login) ved at skrive `/admin/login` i adressen. Gæstens startskærm har ingen medarbejderknap.
2. Log ind med `ADMIN_USERNAME` og `ADMIN_PASSWORD` fra din `.env`.
3. Opret en quiz, vælg sværhedsgrad og tilføj spørgsmål. Hvert spørgsmål skal have 2–4 svarmuligheder, præcis ét korrekt svar samt faktatekst.
4. Gem quizzen som aktiv, så den vises for gæster.
5. Opret efter behov informationssider og affaldshierarkier gennem administrationen.
6. Gå tilbage til startskærmen, vælg Quiz, vælg sværhedsgrad og gennemfør quizzen.

Data fra din LocalDB eller et andet gruppemedlems computer kopieres ikke automatisk til Docker-databaserne. En ny installation kan derfor mangle det indhold, du ser i et andet miljø.

### Adresser i Docker

| Funktion | Adresse |
| --- | --- |
| Gæstens startskærm | `https://localhost:5482/` |
| Medarbejderlogin | `https://localhost:5482/admin/login` |
| Ugens scoreboard | `https://localhost:5482/leaderboard` |
| AuthService-login, POST | `https://localhost:5480/api/auth/login` |
| Aktive quiz, GET | `https://localhost:5481/api/quizzes` |
| Administration af quiz, GET | `https://localhost:5481/api/admin/quizzes` |
| Gennemsnit for de seneste syv døgn, GET | `https://localhost:5483/api/statistics/{quizId}` |
| Ugens top 10 for en quiz, GET | `https://localhost:5483/api/statistics/{quizId}/leaderboard` |

Erstat `{quizId}` med quizens ID. De tilsvarende HTTP-porte er 5080 (Auth), 5081 (Content), 5082 (Blazor) og 5083 (Statistics). Portene er bundet til `127.0.0.1` og er dermed til lokal adgang på værtsmaskinen.

Inde i Docker-netværket bruger applikationerne HTTP og servicenavne, eksempelvis `http://contentservice:8080/`. Disse servicenavne bruges ikke som adresser i browseren.

## Kontrollér, at løsningen virker

### Containerstatus og logs

```powershell
docker compose -p okolariet-spil ps -a
docker compose -p okolariet-spil logs --tail 50 authservice contentservice statisticsservice
docker compose -p okolariet-spil logs --tail 50 contentservice-dapr statisticsservice-dapr
docker compose -p okolariet-spil logs --tail 30 watchtower
```

Containerne skal stå som `Up`. Databaserne og Redis har desuden healthchecks. `Up` alene beviser ikke, at hele quizflowet virker.

### Redis og Dapr

```powershell
docker compose -p okolariet-spil exec -T redis redis-cli PING
docker compose -p okolariet-spil exec -T redis wget -S -O /dev/null -T 5 http://contentservice-dapr:3500/v1.0/healthz
docker compose -p okolariet-spil exec -T redis wget -S -O /dev/null -T 5 http://statisticsservice-dapr:3500/v1.0/healthz
docker compose -p okolariet-spil exec -T redis wget -q -O - -T 5 http://statisticsservice-dapr:3500/v1.0/metadata
```

Forvent `PONG` fra Redis, HTTP 204 fra begge sidecar-healthchecks og abonnementet `quiz-completed` i StatisticsServices sidecar-metadata.

Dapr-portene publiceres ikke på værtsmaskinen. Derfor kaldes de her fra Redis-containeren. Ældre kommandoer med `contentservice:3500` eller `statisticsservice:3500` skal bruge sidecar-navnene ovenfor.

### Gemte quizresultater

Gennemfør en quiz i browseren. Kør derefter:

```powershell
'SELECT TOP (10) Id, QuizId, CorrectCount, TotalQuestions, [Percent], CompletedAt FROM dbo.QuizResults ORDER BY CompletedAt DESC;' | docker compose -p okolariet-spil exec -T statistics-db sh -c 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -d OttoOdderStatistics'
```

Det nyeste resultat står øverst. Sammenhold quiz-ID, antal korrekte svar og tidspunkt med din gennemførte quiz. Resultatet modtages asynkront, så gentag forespørgslen efter kort tid, hvis det endnu ikke fremgår. `CompletedAt` gemmes som UTC.

### API-login i Postman

Send `POST http://localhost:5080/api/auth/login` med **Body → raw → JSON**:

```json
{
  "username": "admin",
  "password": "DIN_ADMIN_ADGANGSKODE"
}
```

Brug dit eget brugernavn og din adgangskode. Ved korrekt login returneres HTTP 200 med `accessToken`. Kopiér tokenet til **Authorization → Bearer Token** på dit admin-request, eksempelvis `GET http://localhost:5081/api/admin/quizzes`.

Admin-endpoints kræver rollen `Admin`. I den nuværende kildekode udløber access-tokenet efter to timer. Log ind igen for at få et nyt; der anvendes ikke refresh-tokens. `JWT_KEY` og `GHCR_TOKEN` må ikke bruges som Bearer-token.

## Opdatering, stop og data

### Publicerede opdateringer

Ved push til `main` bygger GitHub Actions løsningen og kører de automatiserede tests. Hvis disse trin lykkes, publiceres de fire applikationsimages til GHCR med både commit-ID og `latest` som tags.

Watchtower kontrollerer efter opdateringer hvert 60. sekund, mens Docker Desktop og Watchtower kører. AuthService, ContentService, StatisticsService og Blazor er valgt til automatisk imageopdatering. Dapr-sidecars bruger et fast runtime-tag og er markeret med `no-pull`.

Vil du hente og anvende de publicerede images manuelt:

```powershell
docker compose -p okolariet-spil pull
docker compose -p okolariet-spil up -d --no-build
```

Watchtower opdaterer ikke din kildekode, `compose.yaml` eller `.env`. Hent ændringer til Compose gennem Git, og kør derefter `up -d --no-build`. Samme kommando anvender ændringer i `.env`; en almindelig `restart` indlæser ikke nye miljøvariabler.

### Stop og genstart

Stop containerne og behold dem til senere start:

```powershell
docker compose -p okolariet-spil stop
```

Start dem igen med:

```powershell
docker compose -p okolariet-spil up -d --no-build
```

Docker Desktop kan også bruges til Stop og Start af det eksisterende projekt. Efter ændringer i Compose skal du først køre `up` fra terminalen, så containerne opdateres med den nye konfiguration.

Vil du fjerne projektets containere og netværk, men bevare data:

```powershell
docker compose -p okolariet-spil down
```

SQL Server-data ligger i navngivne volumes og bevares, når containere genoprettes med de samme volumes. Redis bruger også et volume. Brug ikke `down -v` som almindelig genstart: `-v` sletter projektets volumes og deres data.

Igangværende quizsessioner ligger i ContentServices hukommelse og forsvinder, når den container genstartes eller opdateres. Allerede gemte statistikresultater ligger i databasen.

Ændringer af `ADMIN_PASSWORD` i `.env` ændrer ikke en eksisterende brugers password. Tilsvarende ændrer en ny databaseadgangskode i `.env` ikke automatisk passwordet i en eksisterende SQL Server-database. Ved ændring af `JWT_KEY` skal begge berørte services opdateres med `up`, og medarbejderen skal logge ind igen.

## Udvikling og automatiserede tests

### Byg dine lokale ændringer i Docker

Den almindelige opsætning ovenfor bruger publicerede images. For at afprøve kildekoden fra din aktuelle branch i Docker, stop først Watchtower, så det ikke erstatter dine lokale builds med images fra `main`:

```powershell
docker compose -p okolariet-spil stop watchtower
docker compose -p okolariet-spil build authservice contentservice statisticsservice blazor
docker compose -p okolariet-spil up -d --no-build authservice contentservice statisticsservice blazor contentservice-dapr statisticsservice-dapr
```

Byg igen efter kodeændringer. Denne opsætning har ikke automatisk hot reload. Når du vil tilbage til de publicerede images, brug kommandoerne under **Publicerede opdateringer**; den samlede `up` starter også Watchtower igen.

### Kør tests uden at starte hele Docker-systemet

Med .NET 10 SDK kan du køre:

```powershell
dotnet restore OttoOdder.sln
dotnet build OttoOdder.sln --configuration Release --no-restore
dotnet test OttoOdder.sln --configuration Release --no-build --no-restore
```

Disse tests erstatter ikke den manuelle integrationstest af Docker, Dapr, Redis og databaseflowet beskrevet ovenfor.

Repositoryet indeholder også VS Code-konfiguration i `.vscode/launch.json` og `.vscode/tasks.json`. Lokal F5-debugging bruger andre porte, lokale databaseforbindelser og Dapr CLI. Compose-filen indlæser `.env` til Docker; den samme fil indlæses ikke automatisk af .NET ved lokal debugging. Denne README beskriver den samlede Docker-opsætning.

## Fejlfinding

| Problem | Kontrol eller handling |
| --- | --- |
| `Angiv ...` ved Compose-start | En variabel mangler eller er tom i `.env`. Kontrollér filnavnet og alle værdier i eksemplet. |
| `not found` ved download | Kontrollér, at image og tag er publiceret, og at din konto har adgang. |
| `unauthorized` fra GHCR | Kontrollér tokenets udløb, `read:packages`, package-adgang og Docker-login. |
| SQL-container stopper | Se databasecontainerens logs, og kontrollér adgangskodekravene. |
| En API-container er `Exited` | Hent dens logs. Fejl i migrationer, konfiguration eller indlæsning af certifikat kan afbryde opstarten. |
| Login giver `401` | Brug de oprindelige administratoroplysninger. Seeden overskriver ikke eksisterende brugere. |
| Admin-request giver `401` | Hent et nyt access-token, og kontrollér, at AuthService og ContentService bruger samme JWT-nøgle. |
| Certifikat mangler eller password er forkert | Kontrollér `certs/aspnetapp.pfx`, og at dets adgangskode matcher `CERT_PASSWORD`. |
| Browseren stoler ikke på HTTPS-certifikatet | Kør `dotnet dev-certs https --trust`. Brug `localhost` i adressen. HTTP på 5080–5083 kan bruges til lokal fejlsøgning. |
| Nye lokale kodeændringer vises ikke | Publicerede images indeholder ikke automatisk din aktuelle branch. Følg afsnittet om lokale Docker-builds. |
| Quiz vises ikke for gæster | Kontrollér, at den er aktiv, at du har valgt den rigtige sværhedsgrad, og at du bruger det miljø, hvor den blev oprettet. |
| Intet resultat i statistikdatabasen | Kontrollér Redis, begge sidecars, abonnementet `quiz-completed` og logs fra ContentService og StatisticsService. |
| Watchtower kan ikke hente images | Kontrollér `GHCR_USERNAME`, `GHCR_TOKEN` og package-adgangen. |
| `cannot join network namespace...` eller `No such container` ved sidecar-start | Gamle containere kan stadig bruge den tidligere delte netværksopsætning. Hent den aktuelle Compose-fil og kør `docker compose -p okolariet-spil up -d --no-build`. |

Ved undersøgelse af en opstartsfejl skal du hente status og logs **før** gentagne genstarter:

```powershell
docker compose -p okolariet-spil ps -a
docker compose -p okolariet-spil logs --since 10m --tail 150 authservice contentservice statisticsservice contentservice-dapr statisticsservice-dapr
```

Del ikke `.env`, tokens eller adgangskoder. `docker compose config` uden `--quiet` kan vise hemmeligheder i outputtet.

## Dokumentation

- [GitHub Container Registry: adgang og login](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [Docker Compose: miljøvariabler og .env](https://docs.docker.com/compose/how-tos/environment-variables/variable-interpolation/)
- [Dapr: konfiguration af .NET-klientens endpoints](https://docs.dapr.io/developing-applications/sdks/dotnet/dotnet-client/dotnet-daprclient-usage/)
- [Watchtower: private registries](https://containrrr.dev/watchtower/usage-overview/)
