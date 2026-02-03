# Research

## Technologiekeuzes  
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


## Waarom geen andere?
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

## Architectuurkeuze — Clean Architecture (Ports & Adapters)

Voor Futbololo stond één doel centraal: de complexe match engine beschermen en testbaar houden, onafhankelijk van UI of opslag. Hieronder volgt een korte analyse van de geëvalueerde opties en de uiteindelijke motivatie voor Clean Architecture.

### 1 Analyse van alternatieve architecturen

#### **1.1 Monolithisch MVC (Model-View-Controller): een traditionele web-app waarbij modellen, views en controllers samen in één codebase zitten.**

**Voordelen:**
- Ondersteunt Rapid Application Development (snelle prototyping en eenvoudige deployment).
- Lage opstartkost en weinig infrastructuurcomplexiteit; één deployment-unit.
- Weinig boilerplate; veel webframeworks bieden out-of-the-box scaffolding.

**Nadelen:**
- Sterke koppeling tussen presentatie, controllers en domeinlogica; businessregels lopen gemakkelijk door naar controllers en ORM-entities.
- Moeilijker te unit-testen zonder zware mocking of integratietests.
- Er kan niet selectief worden geschaald: extra rekenkracht voor de match-engine vereist het opschalen van de gehele applicatie.
Reden van afwijzing: de match engine is de kernwaarde en vereist strikte isolatie en hoge testbaarheid; MVC verstrengelt vaak deze lagen en beperkt herbruikbaarheid.

#### **1.2 Microservices Architecture: applicatie opgesplitst in kleine, zelfstandige services (bv. Auth, Teams, Match Engine).**

**Voordelen:**
- Helder afgebakende verantwoordelijkheden; iedere service kan onafhankelijk worden geschaald en ontwikkeld.
- Geschikt om rekenintensieve componenten (zoals match-simulatie) apart te draaien en te optimaliseren.
- Mogelijkheid voor heterogene technologiekeuzes per service.

**Nadelen:**
- Operationele complexiteit: deployment, monitoring, logging en service discovery vergen extra tooling en maturiteit.
- Distributed transactions en data-consistentie worden complex (eventual consistency, sagas nodig voor domeintransacties).
- Hogere overhead voor kleine teams: CI/CD, netwerk latency en debugging zijn lastiger.
Reden van afwijzing: voor de huidige scope en teamgrootte zou microservices te veel operationele lasten en complexiteit toevoegen zonder duidelijke noodzaak.

### 2 Keuze: Clean Architecture (Hexagonal / Ports & Adapters)
**Opmerking:** vanwege tijdsdruk zijn we op enkele plaatsen afgeweken van de ideale architectuur. 
We hebben in sommige use cases meerdere aggregates aangepast wat in gaat tegen onze architectuur. Dit hebben we gedaan omdat we hier niet genoeg op voorhand hadden over nagedacht en geen alternatief meer konden maken. Het doel is om dit te vervangen door een in-memory eventbus service.

**Motivatie:** Clean Architecture beschermt de domeinlogica door duidelijke grenzen te definiëren via ports (interfaces) en adapters (concrete implementaties). Dit sluit goed aan bij een simulatiegame waarbij regels en berekeningen centraal staan.

**Belangrijkste voordelen:**
- Bescherming van domeinlogica: de match engine blijft onafhankelijk van frameworks en databases.
- Hoge testbaarheid: use-cases en domain-services kunnen getest worden met in-memory adapters.
- Flexibiliteit en herbruikbaarheid: verschillende adapters (REST, CLI, background jobs) kunnen de kern aansturen zonder wijzigingen in businesslogica.
- Technologische onafhankelijkheid: vervang infrastructuurdetails zonder de kern te veranderen.

**Beperkingen:**
- Initiële leercurve en meer boilerplate (interfaces, DTOs, mapping).
- Vereist discipline bij het definiëren van grenzen en dependency-injection.

#### **2.1 Ports en Adapters**

Input-ports (use-cases): definiëren welke acties het systeem uitvoert (bv. SimulateMatchRound, TransferPlayer).

Output-ports (gateways): definiëren wat de kern nodig heeft van buitenaf (bv. persistency, berichten, externe data).

Adapters (REST-controllers, EF-implementaties) implementeren deze ports en draaien aan de rand van de applicatie.

### 3 Implementatie van de lagen in deze oplossing
- `Hattrick.Domain`: entiteiten, value objects en pure domeinregels (match engine).
- `Hattrick.Application`: use-cases, poorten (interfaces) en orkestratie; hier worden scenario's als 'simuleer wedstrijd' gedefinieerd.
- `Hattrick.Infrastructure`: concrete adapters (EF Core persistence, WebApi controllers, externe services).
- `Hattrick.Main`: composition root — DI-configuratie en het samenvoegen van concrete adapters met de ports.

#### **Conclusie:**  
Clean Architecture biedt voor dit project de beste balans tussen isolatie van de complexe match engine, testbaarheid en toekomstige uitbreidbaarheid. Hoewel er extra structuur en discipline vereist is, wegen de voordelen (betere tests, eenvoudiger onderhoud en technologische onafhankelijkheid) ruimschoots op tegen de nadelen voor de aard van Futbololo.

[Back to readme](./README.md)
 
## Onderzoeksaanpak (Hoe onderzocht?)

- Documentatie & benchmarks: we hebben de officiële docs en guides voor .NET 8, EF Core (Npgsql), SignalR en PostgreSQL doorgenomen, aangevuld met TechEmpower benchmarkresultaten om performancerisico’s te beperken.
- Spikes/prototypes: kleine POCs voor real-time events (SignalR), fixture-generatie en de match engine-runner om ontwikkelcomplexiteit en API-ontwerp te valideren voordat we committen.
- Meetbare experimenten: batchsimulaties van 100–1.000 wedstrijden om gemiddelde duur en memory-profiel te checken; query-profiling via EF Core logging voor hotspots.
- Team fit & DX: we hebben tooling/IDE-ondersteuning (Rider/VS), debugging-ervaring en DI/ORM ergonomie geëvalueerd om iteratiesnelheid hoog te houden.
- Container tests: lokale docker-compose runs om integratie (API+DB) en migraties te verifiëren en cold-start gedrag te observeren.

## Trade-offs per Technologie (samengevat)

- .NET 8 Web API
   - Pro: topsnelheid, sterke types, volwassen ecosysteem en tooling; eenvoudige hosting.
   - Con: iets langere compile times dan scripttalen; Windows/Linux build agents vereisen SDK-images.
- EF Core (i.p.v. Dapper/raw SQL)
   - Pro: hoge productiviteit, migraties, tracking en LINQ-projecties; minder boilerplate.
   - Con: overhead t.o.v. Dapper; mitigatie: kritieke queries kunnen later geoptimaliseerd of ge-herwrite worden.
- PostgreSQL (i.p.v. MySQL/SQLite)
   - Pro: rijke SQL features, sterke concurrency, brede tooling; open source.
   - Con: iets zwaarder dan SQLite; vereist init/config (maar afgevangen via docker-compose).
- Blazor Server (i.p.v. WASM/SPA)
   - Pro: eenvoudige deploy (1 proces), first-class SignalR, snelle iteratie; server-side SEO.
   - Con: server resourcegebruik per sessie; afhankelijk van stabiele verbindingen.
- SignalR (i.p.v. raw WebSockets)
   - Pro: hoge productiviteit, reconnect/scale-out patterns, protocolabstractie.
   - Con: minder laag-niveau controle; kleine overhead t.o.v. bare WebSockets.
- Dockerized omgeving
   - Pro: reproduceerbare builds/runs, eenvoudige onboarding, uniforme CI.
   - Con: beperkte overhead vs. native; cold start iets trager.

## Validatie van Keuzes (Hoe gevalideerd?)

- Unit tests op domeinlogica: zie [Hattrick.API/tests/Hattrick.UnitTests](Hattrick.API/tests/Hattrick.UnitTests) voor regels rond `Season`, `TableEntry`, spelers en matchengine-onderdelen.
- End-to-end pad voor live events: real-time publicatie via SignalR (zie [Hattrick.API/src/Hattrick.Infrastructure/WebApi](Hattrick.API/src/Hattrick.Infrastructure/WebApi)) gevalideerd met lokale clients en loginspectie.
- Performancemetingen: batchsimulaties via `MatchSimulationService` met verschillende aantallen wedstrijden om doorvoer en GC-gedrag te observeren.
- Static analysis/quality gate: JetBrains Qodana-config aanwezig ([Hattrick.API/qodana.yaml](Hattrick.API/qodana.yaml)) om codegeur en mogelijke defecten vroeg te detecteren.
- Container-integratie: infrastructuur getest met [docker-compose.yml](docker-compose.yml) voor API+DB; bevestigt migrations en runtime-compatibiliteit.
- Build & test pipeline-lokaal: `dotnet test` (VS Code taak “Run all tests”) om regressies snel te vangen tijdens iteraties.

## Overwogen Alternatieven (kort overzicht)

- Backend: Node.js/NestJS (snellere cold start, maar zwakkere type-zekerheid en mindere fit voor onze C#-domeinmodellen); Java/Spring (sterk, maar zwaardere footprint en minder teamervaring).
- Data: MySQL/MariaDB (brede adoptie, maar minder rijke features dan PostgreSQL voor onze use-cases); SQLite (lichtgewicht, maar onvoldoende voor concurrerende writes en schaalbaarheid).
- Frontend: React/Angular (krachtig voor SPA, maar introduceert een tweede taal/ecosysteem en complexere deploy); Blazor WASM (client offload, maar container-publishing en DX issues voor onze setup).

## Samenvatting

- Keuzes zijn genomen op een mix van performance, productiviteit, team fit en eenvoud in deploy/operationalisatie.
- We hebben alternatieven expliciet vergeleken op DX, featureset, risico’s en validatie in spikes.
- Validatie gebeurde via unit tests, lokale E2E, container runs, profiling en quality gates.