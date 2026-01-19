# Hattrick Clone (Futbololo) - group 12

## Inhoud
   - [Introductie](#introductie)
   - [Quick start](#quick-start)
   - [Features](#features)
   - [Usage](#usage)
   - [Configuration](#configuration)
   - [Tests](#tests)
   - [Troubleshooting](#troubleshooting)
   - [Research links](#research-links)
  
## Introductie
**Futbololo - Voetbalmanagersimulator**  
Futbololo is een webgebaseerde voetbalmanagersimulator waarin je als clubmanager strategische beslissingen neemt over transfers, teamopstellingen en seizoensplanning. Het project is ontwikkeld als bachelorproef voor de opleiding Toegepaste Informatica – Software Engineering (Howest Brugge) en vormt een realistisch simulatieplatform waarin sportieve prestaties, financiën en langetermijnplanning samenkomen.  

**Voor wie:**

- Studenten en docenten die inzicht willen in domeinmodellering, simulatie-architectuur en clean code-principes.

- Geïnteresseerden in voetbalmanagergames en de technische uitdagingen achter spelsimulaties.  

**Waarom:**
Het project onderzoekt hoe complexe voetbaldomeinlogica, zoals wedstrijdsimulaties, transfersystemen en competitiebeheer, gestructureerd kan worden volgens Domain-Driven Design (DDD) en Clean Architecture. Het dient als praktische case study voor het bouwen van onderhoudbare, testbare software met .NET 8, Blazor en PostgreSQL.  

**Kernfunctionaliteiten:**

- Match-engine met realistische wedstrijdsimulatie (momentum, teamchemie, tijdsafhankelijke intensiteit).

- Financieel ecosysteem met gescheiden budgetten en dynamische spelerswaardering.

- Leaguesysteem met automatische schedulering en seizoensbeheer.

- Transfersysteem met contractbeheer en budgettaire constraints.

Futbololo is zowel een speelbare simulator als een referentie-implementatie van software-engineeringprincipes binnen een herkenbaar, uitdagend domein.

## Quick start

Hier vind je hoe je de applicatie opstart.


### Prototype (beta versie)

- Installeer docker ([link voor docker download](https://www.docker.com/get-started/)) en git ([link voor git download](https://git-scm.com/install/)) op uw apparaat. Start docker op.
- Pull de repository waar de beta versie is. Voer één van volgende commandos in de root repository (group-12-hattrick-clone) uit. Als je ssh key wilt gebruiken voer je de tweede command uit, anders en als dat niet werkt alleen de eerste.

   ```powershell
   git clone "https://github.com/howest-ti-sep/hattrick-test-enviroment.git" "../hattrick-test-enviroment"
   ```
   ```powershell
   git clone "git@github.com:howest-ti-sep/hattrick-test-enviroment.git" "../hattrick-test-enviroment"
   ```

- Navigeer naar de root folder van de beta versie (hattrick-test-enviroment):
   ```powershell
   cd "../hattrick-test-enviroment"
   ```

- Start de stack :

   ```powershell
   docker compose up -d
   ```
   Surf nu naar http://localhost:8080/  

**Hoe komt het dat dit zo makkelijk werkt?**  
We hebben van onze backend en frontend docker images gemaakt. Deze leven in een public docker repository van ons. Zo kan iedereen die wilt, de images downloaden en gebruiken met docker. Dit is gratis en makkelijk om te gebruiken.

## Features

Hieronder een korte beschrijving.

De applicatie is een Hattrick-achtige voetbalmanager met kernfunctionaliteiten zoals:

- Gebruikers-accounts en managers
- Clubs en spelersbeheer (squad, transfers)
- Wedstrijdberekening en simulatie (match engine)
- Standings, competities en seizoenslogica
- Real-time updates tijdens wedstrijden

## Usage

### Registratie
Om te beginnen kan je bij het registreren van een account en een manager, kiezen in welke league en met welke club je wilt spelen. Na de registratie wordt je naar het dashboard doorverwezen waar je een klein overzicht krijgt van je werk.  

![Registreer pagina](./readme-images/register-page.png "Registreer pagina")  
![Manager pagina](./readme-images/manager-creation-page.png "Manager pagina")
![League pagina](./readme-images/choose-league-page.png "League pagina")
![Club pagina](./readme-images/choose-club-page.png "Club pagina")


### Dashboard en live match
Op het dashboard kan je het volgende zien: standings, de volgende match die je moet spelen, squad statistieken en het transfer center.  

![Dashboard](./readme-images/dashboard-page.png "Dashboard pagina")

Van uit het dashboard kan je onze hoofd feature starten, de live match. Na het klikken op de 'play match' knop krijg je eerst een overzicht van de spelers in jouw club. Daarna moet je een formation kiezen. Na je de formation hebt gekozen is het tijd om zorgvuldig alle posities van de gekozen formation in te vullen met jouw spelers. Denk hier goed over na want elke speler heeft een hoofd positie. Als je een spits in de goal zet bijvoorbeeld, zal de kans dat er gescoord word tegen jouw, groter zijn dan als je een goalkeeper in het net zet. Als je hier mee klaar bent, krijg je nog een vlug overzicht van al de gemaakte keuzes en statistieken en kan je de live match beginnen.

![Pre](./readme-images/pre-match-page.png "Live match")

Wanneer de match bezig is, word je per minuut geüpdate van events. In de beta versie zijn dit voorlopig alleen maar goal en gele kaart events. Wanneer de match gedaan is kan je kiezen om direct naar het dashboard terug te keren of om naar een matchoverzicht te gaan en de standen van de league.

![Live match](./readme-images/live-match-page.png "Live match")  

![Report match](./readme-images/match-report-page.png "Report match")

### Squad
In de navigatiebalk boven op het scherm kan je navigeren naar 'squad'. Hier vind je een overzicht van al jouw spelers en je financiën. Van hier uit kan je jouw spelers verkopen of hun contract verlengen.  

![Squad page](./readme-images/squad-page.png "Squad page")

### Transfer
Als je navigeert naar de 'transfer' pagina, krijg je een overzicht van de transfer market. Hier kan je spelers kopen voor in jouw team. Je kan makkelijk zoeken naar spelers met de filters en zoekbalk die we hebben voorzien. Als je een speler ziet die je wilt, klik je er op en druk je op de 'buy player' knop. Je kiest vervolgens voor hoeveel seizoenen je deze speler wilt en welk shirtnummer hij krijgt. Dan druk je op 'sign contract' om het officieel te maken. Als dit allemaal is gelukt zou je de speler nu in jouw squad moeten zien staan.

![Transfer page](./readme-images/transfer-page.png "Transfer page")

### Standings
De pagina 'standings' biedt een compleet overzicht van je competitie. Hier bekijk je de ranglijst, de uitslagen en het speelschema. Wil je alleen je eigen wedstrijden zien? Gebruik dan de filter. Ook zie je direct welke posities recht geven op promotie of leiden naar degradatie.

![Standings page](./readme-images/standings-page.png "Standings page")
![Fixtures](./readme-images/fixtures.png "Fixtures")


## Configurations

### Database (PostgreSQL)
| Variabele | Beschrijving | Voorbeeld Waarde |
|-----------|--------------|------------------|
| `POSTGRES_DB` | Databasenaam die bij opstart wordt aangemaakt | `hattrick-db-test` |
| `POSTGRES_USER` | Gebruikersnaam voor database toegang | `hattrickTest` |
| `POSTGRES_PASSWORD` | Wachtwoord voor database gebruiker | `hattrickpwTest` |

**Doel:** PostgreSQL Docker container gebruikt deze om automatisch de database aan te maken.

---

### Client (Blazor Frontend)
| Variabele | Beschrijving | Voorbeeld Waarde |
|-----------|--------------|------------------|
| `ASPNETCORE_ENVIRONMENT` | ASP.NET Core runtime omgeving | `Test` |
| `Api__BaseUrl` | URL naar de backend API | `http://hattrick-api:8080/api` |
| `MatchHub__Url` | URL naar SignalR hub voor live match updates | `http://hattrick-api:8080/matchhub` |

**Notities:**
- `hattrick-api` verwijst naar de **service naam** in Docker Compose
- In Docker networking gebruik je service namen in plaats van localhost
- `__` (dubbele underscore) wordt omgezet naar `:` in appsettings.json (bv. `Api:BaseUrl`)

---

### API (Backend)
| Variabele | Beschrijving | Voorbeeld Waarde |
|-----------|--------------|------------------|
| `ASPNETCORE_ENVIRONMENT` | ASP.NET Core runtime omgeving | `Test` |
| `JWTSETTINGS__SECRET` | Geheime sleutel voor JWT token signing/validatie | `jouw-geheime-sleutel-hier` |
| `JWTSETTINGS__ISSUER` | Wie het token uitgeeft | `http://localhost:8080` |
| `JWTSETTINGS__AUDIENCE` | Voor wie het token bestemd is | `http://localhost:8080` |

---

### Omgevingswaarden
| Waarde | Doel | Configuratiebestanden Geladen |
|--------|------|------------------------------|
| `Development` | Lokale ontwikkeling | `appsettings.json` + `appsettings.Development.json` |
| `Test` | Testomgeving | `appsettings.json` + `appsettings.Test.json` |
| `Production` | Live productie | `appsettings.json` + `appsettings.Production.json` |

---

### Docker Networking Referentie
| Context | URL Patroon | Notities |
|---------|-------------|----------|
| **Binnen Docker** | `http://service-naam:poort` | Containers communiceren via service namen |
| **Lokale Ontwikkeling** | `http://localhost:poort` | Buiten Docker, gebruik localhost |
| **Voorbeeld** | `http://hattrick-api:8080` | API container bereikbaar als `hattrick-api` |

---

### Beveiligingsnotities ⚠️
- **NOOIT** `.env` bestanden committen naar version control. Voor deze beta versie maakt het nu niet uit voor de makkelijkheid van het testen.
- Gebruik in productie secure secret management (Docker Secrets, Azure Key Vault, etc.)
- Voor productie JWT secrets, gebruik lange, cryptografisch willekeurige strings
- Roteer secrets regelmatig in productieomgevingen


## Tests
Vanuit de root folder (group-12-hattrick-clone), voer volgende commands uit:
```cmd
cd .\Hattrick.API\
```
```cmd
dotnet run
```

## Troubleshooting
- We hebben een veld voorzien om een profielfoto toe te voegen aan de manager. Dit hebben we nooit aan de praat gekregen en gaf altijd errors. We hebben deze functionaliteit uit gezet voor nu.
- Voor de flow om een live match te starten zijn we van plan om de lineup automatsich te laten invullen met wat het algoritme denkt de beste spelers hiervoor. Ook kunnen we een manager een standaard lineup laten configureren die hij kan kiezen of kan aanpassen bij het voorbereiden van een match.
- Met het prototype kan je voorlopig maar één seizoen spelen. Meerde seizoenslogica implementeren is hier de oplossing.
- Bij het selecteren van spelers op de locaties van een lineup, is het soms vervelend dat als je mis klikt en nog geen nieuwe positie hebt geselecteerd, je de speler direct veranderd ookal was er al een andere speler op die positie. Een oplossing kan misschien zijn op een kleine warning te geven.

## Research links
This is the link to the research file: [research.md](./RESEARCH.md)



