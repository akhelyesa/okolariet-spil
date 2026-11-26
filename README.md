# Guide til lokal opsætning med Docker

Denne guide bruges af hvert gruppemedlem til at konfigurere og starte projektet på sin egen computer.

## 1. Forudsætninger

- Docker Desktop er installeret og startet med Linux-containers.
- Projektet er hentet fra GitHub.
- Projektets images er publiceret til GHCR.
- Din GitHub-konto har læseadgang til projektets packages.

Kør alle kommandoer i PowerShell fra projektets rodmappe.

## 2. Opret `.env`

Opret en fil med navnet `.env` ved siden af `compose.yaml`.

Indsæt følgende, og erstat alle pladsholdere med dine egne værdier:

```dotenv
AUTH_DB_PASSWORD='DIN_AUTH_DATABASEADGANGSKODE'
CONTENT_DB_PASSWORD='DIN_CONTENT_DATABASEADGANGSKODE'

ADMIN_USERNAME=admin
ADMIN_PASSWORD='DIN_ADMIN_ADGANGSKODE'

GHCR_USERNAME=dit-github-brugernavn
GHCR_TOKEN='DIN_GITHUB_TOKEN'

JWT_KEY='DIN_GENEREREDE_JWT_NØGLE'

CERT_PASSWORD='DIN_CERT_ADGANGSKODE'
```

`CERT_PASSWORD` skal matche adgangskoden til `certs/aspnetapp.pfx`. Filen `.pfx` ligger ikke i git.

Lav certifikatet én gang på din PC, i projektmappen:

```powershell
New-Item -ItemType Directory -Force -Path certs
dotnet dev-certs https -ep "$PWD\certs\aspnetapp.pfx" -p "DIN_CERT_ADGANGSKODE"
```

Brug samme tekst i `-p` som i `CERT_PASSWORD` i `.env`.

Brug ikke mellemrum omkring `=`. Enkelte anførselstegn sikrer, at eksempelvis `$` behandles som en del af værdien.

> `.env` indeholder hemmeligheder og må ikke pushes til GitHub. Filen er allerede tilføjet til `.gitignore`.

## 3. Vælg adgangskoder

Vælg selv værdierne til:

- `AUTH_DB_PASSWORD`: adgangskode til Auth-databasens SQL Server.
- `CONTENT_DB_PASSWORD`: adgangskode til Content-databasens SQL Server.
- `ADMIN_PASSWORD`: adgangskode til administratorlogin i applikationen.

Brug forskellige, lange adgangskoder. Vælg mindst 16 tegn med store og små bogstaver, tal og specialtegn til databaseadgangskoderne.

Undgå semikolon og anførselstegn inde i databaseadgangskoderne, da de indsættes i forbindelsesstrenge.

Hvert gruppemedlem har sine egne lokale databaser og kan vælge egne adgangskoder.

> Administratoren oprettes ved første opstart. Hvis brugeren allerede findes, ændrer en ny `ADMIN_PASSWORD` i `.env` ikke brugerens gemte adgangskode.
>
> En ændring af SQL-adgangskoden i `.env` ændrer heller ikke automatisk adgangskoden i en eksisterende database.

## 4. Generér JWT-nøglen

`JWT_KEY` bruges til at signere og validere JWT-access-tokens. Den er ikke selv et access-token.

Kør følgende i PowerShell:

```powershell
$bytes = New-Object byte[] 32
$random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$random.GetBytes($bytes)
$random.Dispose()

[Convert]::ToBase64String($bytes)
```

Kopiér hele resultatet til `JWT_KEY` i `.env`, inklusive eventuelle `=` til sidst.

Hvert gruppemedlem kan generere sin egen lokale nøgle. Compose sender automatisk samme nøgle til AuthService og ContentService.

> Hvis JWT-nøglen ændres, skal begge API-containers genskabes. Log derefter ind igen for at få et nyt access-token.

## 5. Opret GHCR-token

GHCR er GitHub Container Registry, hvor projektets Docker-images bliver publiceret.

1. Åbn dine personlige **GitHub Settings**.
2. Vælg **Developer settings**.
3. Vælg **Personal access tokens → Tokens (classic)**.
4. Tryk **Generate new token (classic)**.
5. Giv tokenet et navn, eksempelvis `OttoOdder Docker`.
6. Vælg en udløbsdato, der passer til projektperioden.
7. Vælg rettigheden **`read:packages`**.
8. Tryk **Generate token**.
9. Kopiér tokenet med det samme.
10. Indsæt det som `GHCR_TOKEN` i din `.env`.

Indsæt dit eget GitHub-brugernavn som `GHCR_USERNAME`.

Tokenet giver ikke adgang til packages, som din GitHub-konto ikke allerede har adgang til. Kontakt repositoryejeren, hvis du mangler læseadgang.

Watchtower bruger oplysningerne fra `.env` til at hente nye private images.

## 6. Log Docker ind på GHCR

Kør følgende, og erstat brugernavnet:

```powershell
docker login ghcr.io -u DIT_GITHUB_BRUGERNAVN
```

Ved adgangskodeprompten indsætter du din personlige GHCR-token.

**Brug ikke din almindelige GitHub-adgangskode.**

## 7. Hent og start projektet

Kontrollér først, at Compose-konfigurationen er gyldig:

```powershell
docker compose config --quiet
```

Hvis kommandoen ikke viser fejl, hentes applikationernes images:

```powershell
docker compose pull authservice contentservice blazor
```

Start derefter systemet:

```powershell
docker compose up -d --no-build
```

Ved første opstart:

- SQL Server-containers starter.
- API’erne anvender deres eksisterende migrationer.
- AuthService opretter administratoren, hvis brugeren ikke findes.
- Blazor og Watchtower starter.

Dine data fra LocalDB bliver ikke automatisk kopieret til Docker-databaserne.

## 8. Kontrollér status

Vis containers og deres status:

```powershell
docker compose ps
```

Se Watchtowers seneste logs:

```powershell
docker compose logs --tail 30 watchtower
```

Se API’ernes logs:

```powershell
docker compose logs --tail 50 authservice contentservice
```

## 9. Adresser

| Tjeneste | Adresse |
| --- | --- |
| AuthService-login, POST | `http://localhost:5080/api/auth/login` |
| Offentlig quizoversigt, GET | `http://localhost:5081/api/quizzes` |
| Admin-quizoversigt, GET | `http://localhost:5081/api/admin/quizzes` |
| Blazor | `http://localhost:5082` |
| StatisticService, GET gennemsnit | `http://localhost:5083/api/statistics/{quizId}` |
| AuthService-login HTTPS, POST | `https://localhost:5480/api/auth/login` |
| Content HTTPS | `https://localhost:5481` |
| Blazor HTTPS | `https://localhost:5482` |
| StatisticService HTTPS, GET gennemsnit | `https://localhost:5483/api/statistics/{quizId}` |

Fra et rent klon: `docker compose --env-file .env up --build`

Udefra bruges HTTPS på 5480–5483. HTTP 5080–5083 virker stadig. Kald inde i Docker-netværket er `http://` mellem containere, fordi certifikatet er `CN=localhost`.

Admin-endpoints kræver et gyldigt JWT-access-token med rollen `Admin`.

## 10. Hent et JWT-access-token i Postman

Opret dette request:

```http
POST http://localhost:5080/api/auth/login
```

Vælg **Body → raw → JSON**, og brug dine administratoroplysninger fra `.env`:

```json
{
  "username": "admin",
  "password": "DIN_ADMIN_ADGANGSKODE"
}
```

Hvis du har ændret `ADMIN_USERNAME`, skal du bruge det valgte brugernavn.

Et korrekt login returnerer `200 OK` og et svar som:

```json
{
  "accessToken": "eyJ..."
}
```

Kopiér hele værdien af `accessToken`.

På et admin-request vælger du **Authorization → Bearer Token** og indsætter tokenværdien uden anførselstegn. Postman tilføjer selv `Bearer`.

Eksempel:

```http
GET http://localhost:5081/api/admin/quizzes
```

Brug ikke `JWT_KEY` eller `GHCR_TOKEN` som Bearer-token. Access-tokenet udløber efter 30 minutter i den nuværende løsning. Log ind igen for at hente et nyt.

## 11. Automatiske opdateringer med Watchtower

Når ændringer merges til `main`:

1. GitHub Actions bygger løsningen og kører tests.
2. De nye applikationsimages publiceres til GHCR.
3. Watchtower kontrollerer efter opdateringer hvert 60. sekund.
4. Watchtower henter nye images og genskaber de berørte applikationscontainers.

Docker Desktop og Watchtower skal køre på din computer.

Kun AuthService, ContentService og Blazor er valgt til automatisk imageopdatering. Database-volumes bevares.

Watchtower opdaterer ikke din lokale `compose.yaml` eller `.env`. Ved ændringer i Compose skal du hente den nye konfiguration fra GitHub og køre:

```powershell
docker compose up -d --no-build
```

Efter ændringer i `.env` køres samme kommando. `docker compose restart` indlæser ikke nye miljøvariabler.

## 12. Stop projektet

Stop systemet med:

```powershell
docker compose down
```

Databasedata bliver bevaret i Docker-volumes.

> Brug ikke `docker compose down -v` som almindelig genstart. `-v` sletter projektets volumes og dermed databaseindholdet.

## Fejlfinding

| Problem | Mulig årsag eller handling |
| --- | --- |
| `Angiv ...` ved Compose-start | En variabel mangler eller er tom i `.env`. |
| `not found` ved download | Kontrollér, at image og tag er publiceret, og at din konto har adgang. |
| `unauthorized` fra GHCR | Kontrollér tokenets udløb, `read:packages`, package-adgang og Docker-login. |
| SQL-container stopper | Se databasecontainerens logs, og kontrollér adgangskodekravene. |
| Login giver `401` | Kontrollér de oprindelige administratoroplysninger. Seeden overskriver ikke eksisterende brugere. |
| Admin-request giver `401` | Hent et nyt access-token, og kontrollér, at begge API’er bruger samme JWT-nøgle. |
| SSL-fejl på Docker-adresserne | Brug `http://` frem for `https://`. |
| Watchtower kan ikke hente images | Kontrollér `GHCR_USERNAME`, `GHCR_TOKEN` og package-adgangen. |

Del ikke din `.env` eller output, som indeholder tokens og adgangskoder. `docker compose config` uden `--quiet` kan vise hemmeligheder.

## Dokumentation

- [GHCR: login, tokens og adgangsrettigheder](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [Docker Compose: miljøvariabler og .env](https://docs.docker.com/compose/how-tos/environment-variables/variable-interpolation/)
- [Watchtower: private registries](https://containrrr.dev/watchtower/usage-overview/)
