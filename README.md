# Hattrick Clone (Futbololo) - group 12

## Inhoud
   - [Introductie](#introductie)
   - [Hoe start je het project op](#hoe-start-je-het-project-op)
   - [Wat kan je allemaal doen / Mogelijkheden](#wat-doet-de-app--mogelijkheden)
   - [Research](#research)
   - [Architectuurafwijkingen \& improvements](#architectuurafwijkingen--improvements)
   - [Bugs](#bugs)
  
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

## Hoe start je het project op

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

## Wat kan je allemaal doen / Mogelijkheden

Hieronder een korte beschrijving.

De applicatie is een Hattrick-achtige voetbalmanager met kernfunctionaliteiten zoals:

- Gebruikers-accounts en managers
- Clubs en spelersbeheer (squad, transfers)
- Wedstrijdberekening en simulatie (match engine)
- Standings, competities en seizoenslogica
- Real-time updates tijdens wedstrijden

### Registratie
Om te beginnen kan je bij het registreren van een account en een manager, kiezen in welke league en met welke club je wilt spelen. Na de registratie wordt je naar het dashboard doorverwezen waar je een klein overzicht krijgt van je werk.  

![Registreer pagina](./readme-images/register-page.png "Registreer pagina")

### Dashboard en live match
Op het dashboard kan je het volgende zien: standings, de volgende match die je moet spelen, squad statistieken en het transfer center.  

![Dashboard](./readme-images/dashboard-page.png "Dashboard pagina")

Van uit het dashboard kan je onze hoofd feature starten, de live match. Na het klikken op de 'play match' knop krijg je eerst een overzicht van de spelers in jouw club. Daarna moet je een formation kiezen. Na je de formation hebt gekozen is het tijd om zorgvuldig alle posities van de gekozen formation in te vullen met jouw spelers. Denk hier goed over na want elke speler heeft een hoofd positie. Als je een spits in de goal zet bijvoorbeeld, zal de kans dat er gescoord word tegen jouw, groter zijn dan als je een goalkeeper in het net zet. Als je hier mee klaar bent, krijg je nog een vlug overzicht van al de gemaakte keuzes en statistieken en kan je de live match beginnen.

![Pre](./readme-images/pre-match-page.png "Live match")

Wanneer de match bezig is, word je per minuut geüpdate van events. In de beta versie zijn dit voorlopig alleen maar goal en gele kaart events. Wanneer de match gedaan is kan je kiezen om direct naar het dashboard terug te keren of om naar een match overzicht te gaan en de standen van de league.

![Live match](./readme-images/live-match-page.png "Live match")  

![Report match](./readme-images/match-report-page.png "Report match")

### Squad
In de navigatiebalk boven op het scherm kan je navigeren naar 'squad'. Hier vind je een overzicht van al jouw spelers en je financiën. Van hier uit kan je jouw spelers verkopen of hun contract verlengen.  

![Squad page](./readme-images/squad-page.png "Squad page")

### Transfer
Als je navigeert naar de 'transfer' pagina, krijg je een overzicht van de transfer market. Hier kan je spelers kopen voor in jouw team. Je kan makkelijk zoeken naar spelers met de filters en zoekbalk die we hebben voorzien. Als je een speler ziet die je wilt, klik je er op en druk je op de 'buy player' knop. Je kiest vervolgens voor hoeveel seizoenen je deze speler wilt en welk shirtnummer hij krijgt. Dan druk je op 'sign contract' om het officieel te maken. Als dit allemaal is gelukt zou je de speler nu in jouw squad moeten zien staan.

### Standings
De pagina 'standings' biedt een compleet overzicht van je competitie. Hier bekijk je de ranglijst, de uitslagen en het speelschema. Wil je alleen je eigen wedstrijden zien? Gebruik dan de filter. Ook zie je direct welke posities recht geven op promotie of leiden naar degradatie.


## Research

### Technologiekeuzes  
1. **Backend – Waarom .NET 8 Web API?**  
Voor de backend kozen we voor .NET 8 Web API, voornamelijk vanwege de combinatie van performance, productiviteit en ecosystem-ondersteuning:

   * **Hoge performance & schaalbaarheid**  
.NET staat in benchmarks (TechEmpower, 2024) steevast in de top qua request-handling en memory efficiëntie.
Voor een project zoals een Hattrick-achtige voetbalmanager, waar veel simulatie-logica en achtergrondprocessing plaatsvindt, is dit een groot voordeel.

   * **Robuust sterk getypeerd ecosysteem**  
Een voetbalmanagementgame bevat domeinlogica met vele entiteiten (Teams, Players, Matches, Trainings, Leagues,...).
C# en .NET geven een sterk getypeerd, voorspelbaar model waardoor fouten snel op compile-time ontdekt worden.

   * **Moderne minimal API’s**  
.NET 8 biedt compacte, moderne API-ontwikkeling waardoor services snel opgezet kunnen worden.

   * **Uitstekende integratie met EF Core + PostgreSQL**  
EF Core (ORM) maakt migraties, seeding en schema-evolutie makkelijk, zonder veel boilerplate SQL.

    **Conclusie:**
    .NET is een volwassen, toekomstvaste en extreem efficiënte keuze voor een backend die zware logica verwerkt en toch eenvoudig onderhoudbaar moet blijven.  
  

2. **Database – Waarom PostgreSQL?**   
We kiezen voor PostgreSQL om diverse redenen die passen bij het type applicatie dat we bouwen:  

   * **Gratis, open-source en industriegraad**  
PostgreSQL is wereldwijd één van de populairste databases voor professionele applicaties.
Het ondersteunt complexe queries, constraints en transacties, allemaal essentieel voor een game met veel statuswijzigingen.

   * **Sterke dataconsistentie**  
Een voetbalmanager vereist consistente transacties: transfers, wedstrijden, trainingsupdates…
PostgreSQL is ACID-compliant en zeer betrouwbaar voor data-integriteit.

   * **Relational model past perfect bij speldata**  
Entiteiten zoals Users, Teams, Players en Matches hebben duidelijke relaties.
Een relationele database is dus logischer dan een NoSQL-alternatief.

   * **Uitstekende ondersteuning in Docker Compose**  
De database draait eenvoudig in een container en start automatisch mee, ideaal voor developmentteams.

   * **Directe integratie met EF Core**  
Microsoft ondersteunt PostgreSQL via de officiële Npgsql-provider.

    **Conclusie:**
    PostgreSQL biedt stabiliteit, relationele kracht en uitstekende tooling, waardoor het een natuurlijke keuze is voor een datarijke applicatie zoals een voetbalmanager.

  
3. **Frontend – Waarom Blazor Server?**  
We kozen uiteindelijk voor Blazor Server in plaats van Blazor WebAssembly (WASM).
Deze beslissing is genomen omdat Blazor Server beter aansluit bij onze technische vereisten én bij de nood om het project eenvoudig en uniform te kunnen deployen.

   **Waarom geen Blazor WebAssembly (WASM)?**  
   Blazor WASM heeft voordelen, maar in ons project vormden deze punten problemen:

   * **WASM ondersteunt geen PublishContainer / container** builds  
   De officiële .NET container publishing pipeline werkt niet met browser-wasm als runtime.
   Dit maakte het zeer moeilijk om de frontend eenvoudig in Docker te bouwen en te deployen.

   * **Complexere hosting**  
   WASM vereist statische hosting + afzonderlijke API-hosting.
   Dit betekent meerdere processen, extra configuratie en moeilijkere samenwerking via één command.

   * **Slechte ontwikkelervaring in Docker**  
   Wij ervaarden dat Docker-builds soms de oude WASM bestanden cacheten, waardoor de UI niet vernieuwde.
   Dit vertraagde onze workflow aanzienlijk.

   **Conclusie**

   Blazor Server bleek de beste keuze voor dit project omdat het:

   * één command start mogelijk maakt (vereiste)

   * containers & publish wél ondersteunt

   * native SignalR real-time biedt zonder extra configuratie

   * ontwikkeling eenvoudiger en sneller maakt

   * devops & deployment sterk vereenvoudigt

   * Hoewel Blazor WebAssembly technisch indrukwekkend is, paste Blazor Server objectief beter bij de noden van dit project.


### Waarom geen andere?
❌ **1. Geen Node.js / Express (JavaScript backend)**  
We kozen niet voor Node.js omdat .NET een veel sterkere type safety, betere security frameworks en een uniformere architectuur biedt. Voor ons team is een consistente C# codebase efficiënter.  

❌ **2. Geen React / Angular frontend**  
Blazor server maakt het mogelijk om de volledige applicatie in één taal (C#) te bouwen. Dit vermindert complexiteit en verhoogt productiviteit.  

❌ **3. Geen MySQL/MariaDB als database**  
We kozen PostgreSQL omdat het een zeer moderne, krachtige en veilige open-source database is. Het biedt features die MySQL nog steeds mist.  
PostgreSQL biedt:

* Betere JSONB ondersteuning

* Sterkere en completere SQL features

* Geavanceerde index types

* Volledige ACID betrouwbaarheid

* Betere concurrency

* Richer datatypes (arrays, ranges, enums, hstore…)

MySQL mist veel van deze features of implementeert ze minder robuust.


## Architectuurafwijkingen & improvements

Opmerking: vanwege tijdsdruk zijn we op enkele plaatsen afgeweken van de ideale architectuur. Belangrijke punten:

- Tests: unit- en integratietests zijn aanwezig, maar coverage kan verhoogd worden voor kritieke business flows.
- Refactors kunnen zeker nog gebeuren
- We hebben in sommige use cases meerdere aggregates aangepast wat in gaat tegen onze architectuur. Dit hebben we gedaan omdat we hier niet genoeg op voorhand hadden over nagedacht en geen alternatief meer konden maken. Het doel is om dit te vervangen door een in-memory eventbus service.
- Voor de flow om een live match te starten zijn we van plan om de lineup automatsich te laten invullen met wat het algoritme denkt de beste spelers ervoor. Ook kunnen we een manager een standaard lineup laten configureren die hij kan kiezen of kan aanpassen bij het voorbereiden van een match.
- Met het prototype kan je voorlopig maar één seizoen spelen. Uiteraard zal dit in de toekomst veranderen.
- Het krijgen van geld is ook nog niet in het prototype maar dit zal gebeuren door onder andere winnen van matches of spelers te verkopen. In de verdere toekomst kunnen we dit nog uitbreiden door tickets te verkopen voor een match of events van de club te laten uitvoeren dat geld oplevert.

### Architectuurkeuze — Clean Architecture (Ports & Adapters)

Voor Futbololo stond één doel centraal: de complexe match engine beschermen en testbaar houden, onafhankelijk van UI of opslag. Hieronder volgt een korte analyse van de geëvalueerde opties en de uiteindelijke motivatie voor Clean Architecture.

3.2 Analyse van alternatieve architecturen

3.2.1 Monolithisch MVC (Model-View-Controller)
: een traditionele web-app waarbij modellen, views en controllers samen in één codebase zitten.

Voordelen:
- Ondersteunt Rapid Application Development (snelle prototyping en eenvoudige deployment).
- Lage opstartkost en weinig infrastructuurcomplexiteit; één deployment-unit.
- Weinig boilerplate; veel webframeworks bieden out-of-the-box scaffolding.

Nadelen:
- Sterke koppeling tussen presentatie, controllers en domeinlogica; businessregels lopen gemakkelijk door naar controllers en ORM-entities.
- Moeilijker te unit-testen zonder zware mocking of integratietests.
- Er kan niet selectief worden geschaald: extra rekenkracht voor de match-engine vereist het opschalen van de gehele applicatie.
Reden van afwijzing: de match engine is de kernwaarde en vereist strikte isolatie en hoge testbaarheid; MVC verstrengelt vaak deze lagen en beperkt herbruikbaarheid.

3.2.2 Microservices Architecture
: applicatie opgesplitst in kleine, zelfstandige services (bv. Auth, Teams, Match Engine).

Voordelen:
- Helder afgebakende verantwoordelijkheden; iedere service kan onafhankelijk worden geschaald en ontwikkeld.
- Geschikt om rekenintensieve componenten (zoals match-simulatie) apart te draaien en te optimaliseren.
- Mogelijkheid voor heterogene technologiekeuzes per service.

Nadelen:
- Operationele complexiteit: deployment, monitoring, logging en service discovery vergen extra tooling en maturiteit.
- Distributed transactions en data-consistentie worden complex (eventual consistency, sagas nodig voor domeintransacties).
- Hogere overhead voor kleine teams: CI/CD, netwerk latency en debugging zijn lastiger.
Reden van afwijzing: voor de huidige scope en teamgrootte zou microservices te veel operationele lasten en complexiteit toevoegen zonder duidelijke noodzaak.

3.3 Keuze: Clean Architecture (Hexagonal / Ports & Adapters)

Motivatie: Clean Architecture beschermt de domeinlogica door duidelijke grenzen te definiëren via ports (interfaces) en adapters (concrete implementaties). Dit sluit goed aan bij een simulatiegame waarbij regels en berekeningen centraal staan.

Belangrijkste voordelen:
- Bescherming van domeinlogica: de match engine blijft onafhankelijk van frameworks en databases.
- Hoge testbaarheid: use-cases en domain-services kunnen getest worden met in-memory adapters.
- Flexibiliteit en herbruikbaarheid: verschillende adapters (REST, CLI, background jobs) kunnen de kern aansturen zonder wijzigingen in businesslogica.
- Technologische onafhankelijkheid: vervang infrastructuurdetails zonder de kern te veranderen.

Beperkingen:
- Initiële leercurve en meer boilerplate (interfaces, DTOs, mapping).
- Vereist discipline bij het definiëren van grenzen en dependency-injection.

3.3.1 Ports en Adapters

Input-ports (use-cases): definiëren welke acties het systeem uitvoert (bv. SimulateMatchRound, TransferPlayer).

Output-ports (gateways): definiëren wat de kern nodig heeft van buitenaf (bv. persistency, berichten, externe data).

Adapters (REST-controllers, EF-implementaties) implementeren deze ports en draaien aan de rand van de applicatie.

3.4 Implementatie van de lagen in deze oplossing
- `Hattrick.Domain`: entiteiten, value objects en pure domeinregels (match engine).
- `Hattrick.Application`: use-cases, poorten (interfaces) en orkestratie; hier worden scenario's als 'simuleer wedstrijd' gedefinieerd.
- `Hattrick.Infrastructure`: concrete adapters (EF Core persistence, WebApi controllers, externe services).
- `Hattrick.Main`: composition root — DI-configuratie en het samenvoegen van concrete adapters met de ports.

Conclusie

Clean Architecture biedt voor dit project de beste balans tussen isolatie van de complexe match engine, testbaarheid en toekomstige uitbreidbaarheid. Hoewel er extra structuur en discipline vereist is, wegen de voordelen (betere tests, eenvoudiger onderhoud en technologische onafhankelijkheid) ruimschoots op tegen de nadelen voor de aard van Futbololo.

## Bugs

