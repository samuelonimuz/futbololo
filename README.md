# group-12-hattrick-clone

## Research

### Research — Technologiekeuzes  
1. **Backend – Waarom .NET 8 Web API?**  
Voor de backend kozen we voor .NET 8 Web API, voornamelijk vanwege de combinatie van performance, productiviteit en ecosystem-ondersteuning:

   * Hoge performance & schaalbaarheid  
.NET staat in benchmarks (TechEmpower, 2024) steevast in de top qua request-handling en memory efficiëntie.
Voor een project zoals een Hattrick-achtige voetbalmanager, waar veel simulatie-logica en achtergrondprocessing plaatsvindt, is dit een groot voordeel.

   * Robuust sterk getypeerd ecosysteem  
Een voetbalmanagementgame bevat domeinlogica met vele entiteiten (Teams, Players, Matches, Trainings, Competitions,...).
C# en .NET geven een sterk getypeerd, voorspelbaar model waardoor fouten snel op compile-time ontdekt worden.

   * Moderne minimal API’s  
.NET 8 biedt compacte, moderne API-ontwikkeling waardoor services snel opgezet kunnen worden.

   * Uitstekende integratie met EF Core + PostgreSQL  
EF Core (ORM) maakt migraties, seeding en schema-evolutie makkelijk, zonder veel boilerplate SQL.

    **Conclusie:**
    .NET is een volwassen, toekomstvaste en extreem efficiënte keuze voor een backend die zware logica verwerkt en toch eenvoudig onderhoudbaar moet blijven.  
  

2. **Database – Waarom PostgreSQL?**   
We kiezen voor PostgreSQL om diverse redenen die passen bij het type applicatie dat we bouwen:  

   * Gratis, open-source en industriegraad  
PostgreSQL is wereldwijd één van de populairste databases voor professionele applicaties.
Het ondersteunt complexe queries, constraints en transacties, allemaal essentieel voor een game met veel statuswijzigingen.

   * Sterke dataconsistentie  
Een voetbalmanager vereist consistente transacties: transfers, wedstrijden, trainingsupdates…
PostgreSQL is ACID-compliant en zeer betrouwbaar voor data-integriteit.

   * Relational model past perfect bij speldata  
Entiteiten zoals Users, Teams, Players en Matches hebben duidelijke relaties.
Een relationele database is dus logischer dan een NoSQL-alternatief.

   * Uitstekende ondersteuning in Docker Compose  
De database draait eenvoudig in een container en start automatisch mee, ideaal voor developmentteams.

   * Directe integratie met EF Core  
Microsoft ondersteunt PostgreSQL via de officiële Npgsql-provider.

    **Conclusie:**
    PostgreSQL biedt stabiliteit, relationele kracht en uitstekende tooling, waardoor het een natuurlijke keuze is voor een datarijke applicatie zoals een voetbalmanager.

  
3. **Frontend – Waarom Blazor Server?**
We kozen uiteindelijk voor Blazor Server in plaats van Blazor WebAssembly (WASM).
Deze beslissing is genomen omdat Blazor Server beter aansluit bij onze technische vereisten én bij de nood om het project eenvoudig en uniform te kunnen deployen.

   **Waarom geen Blazor WebAssembly (WASM)?**  
   Blazor WASM heeft voordelen, maar in ons project vormden deze punten problemen:

   * WASM ondersteunt geen PublishContainer / container builds  
   De officiële .NET container publishing pipeline werkt niet met browser-wasm als runtime.
   Dit maakte het onmogelijk om de frontend eenvoudig in Docker te bouwen en te deployen.

   * Complexere hosting  
   WASM vereist statische hosting + afzonderlijke API-hosting.
   Dit betekent meerdere processen, extra configuratie en moeilijkere samenwerking via één command.

   * Slechte ontwikkelervaring in Docker  
   Wij ervaarden dat Docker Builds soms de oude WASM bestanden cachede, waardoor de UI niet vernieuwde.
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
Blazor WASM maakt het mogelijk om de volledige applicatie in één taal (C#) te bouwen. Dit vermindert complexiteit en verhoogt productiviteit.  

❌ **3. Geen MySQL/MariaDB als database**  
We kozen PostgreSQL omdat het de modernste, krachtigste en veiligste open-source database is. Het biedt features die MySQL nog steeds mist.  
PostgreSQL biedt:

* Betere JSONB ondersteuning

* Sterkere en completere SQL features

* Geavanceerde index types

* Volledige ACID betrouwbaarheid

* Betere concurrency

* Richer datatypes (arrays, ranges, enums, hstore…)

MySQL mist veel van deze features of implementeert ze minder robuust.

### Realtime wedstrijden met SignalR
We gebruiken SignalR om live updates van goals, kaarten en score direct naar alle spelers te sturen. Zo ervaren gebruikers de wedstrijd real-time zonder verversen. Andere opties zoals polling of SSE waren minder efficiënt, minder betrouwbaar of beperkter in browserondersteuning.
