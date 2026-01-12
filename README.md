# Hattrick Clone (Futbololo) - group 12

## Inhoud
  - [Hoe start je het project op](#hoe-start-je-het-project-op)
  - [Wat doet de app / Mogelijkheden](#wat-doet-de-app--mogelijkheden)
  - [Research](#research)
  - [Bugs](#bugs)
  - [Architectuurafwijkingen \& improvements](#architectuurafwijkingen--improvements)

## Hoe start je het project op

Hier vind je hoe je de applicatie opstart.


### Prototype (beta versie)

- Installeer docker en git op uw apparaat.
- Pull de repository waar de beta versie is. Voer één van volgende commandos in de root repository (group-12-hattrick-clone). Als je ssh key wilt gebruiken voor je de tweede command uit, anders alleen de eerste.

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

## Wat je met de app kunt / Mogelijkheden

Hieronder een korte beschrijving.

De applicatie is een Hattrick-achtige voetbalmanager met kernfunctionaliteiten zoals:

- Gebruikers-accounts en managers
- Clubs en spelersbeheer (squad, transfers)
- Wedstrijdberekening en simulatie (match engine)
- Standings, competities en seizoenslogica
- Real-time updates tijdens wedstrijden

### Registratie
Om te beginnen kan je bij het registreren van een account en een manager, kiezen in welke league en met welke club je wilt spelen. Na de registratie wordt je naar het dashboard doorverwezen waar je een klein overzicht krijgt van je werk.

### Dashboard en live match
Op het dashboard kan je het volgende zien: standings, de volgende match die je moet spelen, squad statistieken en het transfer center.

Van uit het dashboard kan je onze hoofd feature starten, de live match. Na het klikken op de 'play match' knop krijg je eerst een overzicht van de spelers in jouw club. Daarna moet je een formation kiezen. Na je de formation hebt gekozen is het tijd om zorgvuldig alle posities van de gekozen formation in te vullen met jouw spelers. Denk hier goed over na want elke speler heeft een hoofd positie. Als je een spits in de goal zet bijvoorbeeld, zal de kans dat er gescoord word tegen jouw, groter zijn dan als je een goalkeeper in het net zet. Als je hier mee klaar bent, krijg je nog een vlug overzicht van al de gemaakte keuzes en statistieken en kan je de live match beginnen.

Wanneer de match bezig is, word je per minuut geüpdate van events. In de beta versie zijn dit voorlopig alleen maar goal en gele kaart events. Wanneer de match gedaan is kan je kiezen om direct naar het dashboard terug te keren of om naar een match overzicht te gaan en de standen van de league.

### Squad
In de navigatiebalk boven op het scherm kan je navigeren naar 'squad'. Hier vind je een overzicht van al jouw spelers en je financiën. Van hier uit kan je jouw spelers verkopen of hun contract verlengen.

### Transfer
Als je navigeert naar de 'transfer' pagina, krijg je een overzicht van de transfer market. Hier kan je spelers kopen voor in jouw team. Je kan makkelijk zoeken naar spelers met de filters en zoekbalk die we hebben voorzien. Als je een speler ziet die je wilt, klik je er op en druk je op de 'buy player' knop. Je kiest vervolgens voor hoeveel seizoenen je deze speler wilt en welk shirtnummer hij krijgt. Dan druk je op 'sign contract' om het officieel te maken. Als dit allemaal is gelukt zou je de speler nu in jouw squad moeten zien staan.

### Standings
De pagina 'standings' biedt een compleet overzicht van je competitie. Hier bekijk je de ranglijst, de uitslagen en het speelschema. Wil je alleen je eigen wedstrijden zien? Gebruik dan de filter. Ook zie je direct welke posities recht geven op promotie of leiden naar degradatie.


## Research

Korte samenvatting van de belangrijkste technische keuzes:

- Backend: .NET 8 Web API — gekozen vanwege performance, type-safety en een rijk ecosysteem (EF Core, DI, goede tooling).
- Database: PostgreSQL — ACID, sterke SQL-features en goede integratie via Npgsql/EF Core.
- Frontend: Blazor Server — gekozen omdat het eenvoudig in containers te gebruiken is, één-command opstart mogelijk maakt en native SignalR ondersteunt.

Meer detail:

- .NET 8 geeft hoge performance en eenvoudig onderhoud dankzij statische types en goede testmogelijkheden.
- PostgreSQL is robuust voor relationele speldata en werkt goed in Docker Compose.
- Blazor Server voorkomt de publish/container-problemen die we met Blazor WASM ervaarden en sluit aan op onze requirement om één command te kunnen gebruiken.



## Bugs

Huidige bekende issues (kort overzicht). Als je iets ziet, voeg het toe aan de issue tracker:

- Database seeds/migrations kunnen falen als de DB niet correct geconfigureerd is (controleer `init-db.sql` en `.env`).
- Sommige edge-cases in de match-simulatie kunnen leiden tot onaangekondigde exceptions tijdens load testing.
- (Voeg hier concrete bug-issues en links naar GitHub issues toe wanneer beschikbaar.)


## Architectuurafwijkingen & improvements

Titelvoorstel: "Known architectural deviations & improvements" of in het Nederlands: "Afwijkingen van de architectuur en verbeterpunten".

Opmerking: vanwege tijdsdruk zijn we op enkele plaatsen afgeweken van de ideale architectuur. Belangrijke punten:

- Tijdelijke shortcuts: sommige services bevatten extra logging of directe repository-aanroepen die we later via interfaces willen abstraheren.
- Single-responsibility: sommige klassen doen momenteel meerdere dingen (business logic + infrastructuur) — refactor naar duidelijke services is gepland.
- Tests: unit- en integratietests zijn aanwezig, maar coverage kan verhoogd worden voor kritieke business flows.

Aanbevolen vervolgstappen:

1. Refactor repository/service boundaries waar infrastructuurlogica in application-services is terechtgekomen.
2. Centraliseer alle connection-string en environment-configuratie (via `.env`/Compose in dev, Azure KeyVault/secret manager in productie).
3. Voeg extra unit-tests voor match-simulatie en critical business logic.


---

Als je wilt, kan ik het README nog verder uitbreiden met:

- Concrete commands voor migration/apply-db
- Stappen voor contribution/PR-workflow
- Links naar belangrijke projectbestanden (Program.cs, Dockerfile, publish profile)

Laat me weten welke extra details je in het README wilt opnemen (bijv. exacte commands voor migrations of CI-stappen) en ik werk het bij.


DELETE later:
- improvement, de lineup en formation in client
- we hebben nog niks voor als een contract van een speler verloopt
- meerdere seizoenen
- lonen worden niet uitbetaald (scammer get scammed)