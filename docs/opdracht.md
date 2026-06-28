Pagina 1 van 10
FestivalTickets (PROG6 Assessment)
蚘蚓蚔蚕蚖蚗Doel van de opdracht
Je ontwikkelt een ASP.NET Core MVC-webapplicatie voor twee typen gebruikers, een bezoeker (role: Customer) die
festivaltickets kan boeken en de manager (role: Administrator) van een festivalorganisatiebedrijf, die boekingen en
‘loyalty cards’ voor klanten kan beheren.
Deze opdracht bouwt verder op de PROG5-assessment-opdracht “FestivalPakettenConfigurator” waarmee de
manager festivalpakketten kan ontwerpen. Voor de volledigheid is die opdracht ook beschikbaar op Brightspace
naast deze opdracht. zie : FestivalpakkettenConfigurator_Opdracht_PRG5_v1.pdf , je hoeft hier niets mee te doen, je
kunt het raadplegen als je wilt.
Als je die opdracht al hebt gebouwd mag je daarmee verder werken, maak dan een copy en rename de app naar
“PROG6-FestivalTickets”. Als je de opdracht niet hebt gebouwd, no worries, dan mag je die functionaliteit
achterwege laten, maak dan enkel de views extra zoals beschreven in de eisen in dit document.
Dit document is volledig “self-contained”, alles waar je aan moet voldoen staat hierin beschreven.
Een ticket bestaat uit een toegangsbewijs plus aanvullingen (items), dat is een samengesteld pakket. Een pakket
bestaat uit een basisprijs (toegangsprijs tot het festival, admission) en diverse optionele onderdelen (items) zoals
camping, parking, etc. Een ticket is wat een klant kan boeken. Een pakket is synoniem met ticket. Een pakket is wat
de manager samengesteld heeft in de “PROG5- FestivalPakettenConfigurator”. Je kunt tickets == pakketten dmv
‘SEED’ in de database zetten, dus je hoeft geen werk uit PROG5 extra te doen.
Pagina 2 van 10
De hoofdfunctionaliteit van deze PROG6-App is het boeken van festivaltickets. Hierbij volgt een user een
boekingsproces in vijf stappen. Dit wordt ook wel een ‘Booking-Wizard’ genoemd. In het kort: Stap1: kies een
festival. Stap2: kies een ticket. Stap3: kies extra items. Stap4: login (of registreer) als dat nog niet gedaan is. Stap 5:
bevestig de boeking. Bij de laatste stap zou ook on-line betalen gedaan moeten worden, maar dat hoort niet bij
deze opdracht.
Een bezoeker (role: Customer) kan inloggen met bestaand account of zich registreren voor een account. Een
bezoeker kan festivaltickets boeken waarbij diverse kortingen toegepast kunnen worden zoals: vroegboekkorting,
kwantumkorting, e.d. Een klant kan zijn eerder geplaatste boekingen “MyBookings” bekijken en een boeking inzien.
Een manager (role: Administrator) kan een overzicht van alle boekingen zien, een boeking inzien of verwijderen en
aan klanten een ‘Loyalty-Card’ toekennen of afnemen.
蚘蚓蚔蚕蚖蚗Leerdoelen
 Authentication: Implement ASP.NET Core Identity (rollen, claims)
 Authorization: Beveilig controllers
 Architecture: Pas het Strategy design pattern toe voor kortingen
 Testing: Schrijf unit tests voor business logic, pricing/discounts
 Validation: Handhaaf field-, model-, business-level validatie
뮂뮀뮁뮃Technische vereisten op een rij
Must Haves
Nog steeds geldig (ook al in de PROG5 opdracht)
o ASP.NET Core 8 of 9, MVC
o Entity Framework met Code First aanpak
o Dataopslag in MS SQL Server
o Migrations voor databasebeheer
o Seed data bij eerste creatie van de database, voor vulling zie verderop in dit doc.
o LINQ voor dataquery’s
o Model classes staan in een aparte Class Library
o Gebruik van ViewModels als abstractielaag tussen Model en View
o GUI is 100% functioneel en foutloos
Nieuw
o Validation on all fields and models
o MS Identity Framework met Roles (Customer en Administrator) voor authentication & authorization
o Design Pattern for discount strategies
o UnitTests for business logic with code coverage
Should Haves
o Bij ‘Discount Loyalty Card’ gebruik:
- ‘claims’ uit MS Identity Framework
o Bij Testing gebruik:
- Mocking *
- Repository Pattern **
- inMemoryRepository ***
Mocking is used for: Unit testing (isolate & test one method/class)
Repository Pattern is used for: Abstracting data access in production
code
InMemoryRepository is used for: Integration/workflow testing without
database
Pagina 3 van 10
* Mocking is used for isolating the code under test by creating fake dependencies with controlled behavior, without executing real
implementation logic.
** Repository Pattern is used for abstracting data access logic so your application can switch between different data sources
(database, in-memory, API etc.) without changing business logic.
*** InMemoryRepository is used for integration/workflow testing, development, and demos without requiring a real database
connection.
Nice to Haves
o Gebruik MS Visual Studio Enterprise 2022 of 2026
o Gebruik MS SQLServer Management Studio v21 of v22
o GUI Responsive, goodlooking
o Gebruik Bootstrap
Not Allowed
- Cascade delete is niet toegestaan in de database.
- Geen AJAX techniek (valt buiten de scope)
- Geen React, Angular, of ander (JS based) Framework. (valt buiten de scope)
Allowed
 Javascript (eigen scripts)
 Scaffolding bij Controller/Views
 Gebruik van Rider
 Gebruik van ReSharper
 Gebruik van AI (mits je alles begrijpt en uit kunt leggen)
념녑녒녓녔Vereiste schermen
 Views for all:
o Welcome
 Views for Administrator
o R: list of all Bookings
o D: Delete 1 Booking
o RU: Grant & Revoke ‘Loyalty-Card’ to customers
 Views for Customer:
o C: ‘Booking-Wizard’ (includes 5 STEPS)
o R: view list of own Bookings
o R: view the invoice of a booking (is also STEP5 of the Wizard)
o RU: own profile, just First & LastName
 Views for not-logged-in user:
o C: create account (Register)
o log-in

Pagina 4 van 10
굽굾굿궀긍긎긏긐긑 User Stories, vereiste implementatie.
1. As a ‘Customer’ I want to book ticket(s) and occasionally extra items
2. As a 'Customer' I want to be able to login and logout the WebApp.
3. As a 'Customer' I want to see all the bookings I made to look back on my booking history.
4. As a 'Customer' I want to see the invoice for a booking made by me to check it.
5. As a ‘Customer’ I want to see and update my first- & last name if I misspelled it.
6. As an 'Anonymous User' I want to see all available tickets for all festivals to decide if I want to book one.
7. As an 'Anonymous User' I want to register for an account to use it for the booking process.
8. As an 'Administrator' I want to see all the bookings for all the customers to visually check the DB table.
9. As an 'Administrator' I want to view an individual booking (this is the invoice) to check correctness.
10. As an 'Administrator' I want to delete an individual booking to clean a record from the DB table.
11. As an 'Administrator' I want to grant/revoke a "Loyalty Card" 'claim' to a customer for discounts.

Pagina 5 van 10뮊뮇뮈뮉Datamodel
Entiteiten:
Festivals vb
Name De naam van het festival Intents
Place Waar het festival gehouden wordt Oisterwijk
Logo Een (kleine) afbeelding (png)
Description Korte beschrijving van het (karakter) van het
Festival. Een driedaags allround festival met
vooral focus op de hardere stijlen.
BasicPrice Toegangsprijs voor 1 bezoeker €50
StartDate begindatum 5-6-2026
EndDate einddatum 7-6-2026
Packages
Name naam van het pakket “Budget deal”,
“Ultimate Experience”
Pagina 6 van 10
Items
Name naam van het item “t-shirt size L”
Type ITEMTYPE (enum), één uit de lijst. (enum zie verderop)
Price prijs van het item (één stuk) €17,50
PackageItems Koppeltabel tussen: Package - Item
Quantity aantal (stuks) van het item
Customers Geregistreerde klant accounts voor boeking
Id Primary Key in this table
FirstName (trivial)
LastName (trivial)
Email (trivial)
UserId Foreign Key to AspNetUsers
AspNetUsers Uit IndentityFramework voor login
Id Primary Key in this table
Bookings
PackageId Foreign Key to Packages
Quantity Het aantal tickets dat is geboekt
CustId Foreign Key to Customers
BookingDate Datum en tijdstip van bevesten van booking
TotalPricePaid Bevestigde Totaalprijs
BookingItems Koppeltabel tussen: Booking - Item
BookingId Foreign Key to Bookings
ItemId Forein Key to Items
Quantity aantal (stuks) van het item
Functionele werking van de WebApp
골곩곪곫곬TIP: Bekijk de video-playlist van de voorbeeld app. De link staat op Brightspace bij deze opdracht.
- Als de App start opent een ‘welkom’ scherm.
- Op iedere view staat altijd duidelijk welke gebruiker (of geen) is ingelogd.
- Een anonieme gebruiker mag het bookings-process starten, maar moet zich bij STAP4 alsnog identificeren
(of registeren als hij nog geen account heeft).
vanuit 'Administrator' point-of-view
- Een 'Administrator' kan geen tickets boeken, dus het welkom-scherm wordt wel zichtbaar maar daarna
wordt de lijst van boekingen van alle klanten getoond.
- Een Package is een Festivaltoegangskaartje met bijbehorende PackageItems. Bij Iedere ItemType (enum)
{Camping, Food_and_Drinks, Parking, Merchandise, VIPAccess, Other} kan maar 1 Item gekozen worden, maar
daarvan kunnen wel meerdere exemplaren zijn (quantity).
- Omdat er precies 6 ItemTypes (enum) zijn kunnen dus max 6 Items aan een Package worden toegevoegd,
per Item 1 of meerdere examplaren. (quantity)
- Bij het uitrekenen van de packageprijs (ticketprice) wordt de basicprice (admission) van festival gebruikt
en daarbij opgeteld de prijs van ieder Item (each) vermenigvuldigd met het aantal (quantity) van dat item.
- De Items in de database zijn onafhankelijk van welk Festival dan ook.
Pagina 7 van 10
• voorbeeld: een parkeerplaats is een parkeerplaats, dat geldt voor ieder festival.
• voorbeeld: een T-shirt is een T-shirt, maar het voelt niet logisch dat er bedrukte T-shirts kunnen
zijn en dat je niet weet wat de opdruk is. Het voelt ook niet logisch dat een itemprijs overal
hetzelfde is. Daar moet je je nu niet aan storen. Maak de Items gewoon "universeel bruikbaar" Dus:
{ "parkeerplaats", "T-shirt", etc...}
- De geboekteItems en de packageItems hebben geen vastgelegde prijs met timestamp. Dat is raar want als
de Item-prijs nu wijzigt, dan wijzigen de prijzen van packages en boeking waarin items zijn gebruikt ook
mee. Daar moet je je nu ook niet aan storen .
 Deze App is een vereenvoudiging. Dit is gekozen om ontwikkeltijd te besparen.
vanuit 'Customer' point-of-view
- Een Package heet dan een Ticket. Het is synoniem. De gedachte hierachter is 'Administrator' stelt packages
samen en een 'Customer' boekt een of meerder tickets.
- per booking kan maar 1 ticket(type) gekozen worden. Er kunnen wel meerdere exemplaren (quantity)
daarvan besteld worden in een booking.
- Als een Ticket is gekozen kan de Customer zelf ook nog extra items toevoegen. Hierbij kan hij kiezen wat hij
maar wil er is geen limiet op ItemTypes of Item of aantal. Er is de volledige lijst van Items beschikbaar uit
uit te kiezen.
- Wizard voor het plaatsen van een Booking.
• STAP1: Festival kiezen
 kies een festival uit de lijst
 bouw hiervoor een view met beschikbare festivals (die in de toekomst liggen).
 maak een datum filter [van - tot]
• STAP2: Ticket kiezen
 kies een beschikbaar ticket en geef het gewenste aantal daarvan.
 default is 1.
 0 of minder is niet toegestaan.
• STAP3: Extra Items kiezen
 de customer kan uit de hele lijst van Items kiezen en aantal exemplaren opgeven.
• STAP4: Authenticatie
 als de user is ingelogd met role 'Customer' mag deze stap overgeslagen worden.
 als de user anonymous is, dan moet nu ingelogd worden als voorwaarde om naar de
volgende stap te kunnen.
 indien de user geen account heeft, kan nu Registreren gedaan worden, daarna is de user
logged-in.
 voorwaarde is dat de role 'Customer' gebruikt moet worden bij Inloggen en ook (indien van
toepassing) bij Registreren.
• STAP5: Invoice
 bevestigt de Booking
Pagina 8 van 10
 het betalen zelf hoef je niet te bouwen.
 de Booking komt nu in de database en kan daarna via "MyBookings" ingezien worden.
• Algemeen:
 tussen de stappen moet een [Back] optie zijn zodat naar de vorige stap teruggekeerd kan
worden. Daarbij mogen de gekozen en invulde waarden niet gereset worden. Dus zolang de
user in de Wizard zit, blijft de input bewaard, totdat:
 of de Booking wordt bevestigd, aan het eind van STAP5, waardoor de definitieve
boeking in de database komt en de Wizard stopt.
 of de Wizard wordt gecanceld, waardoor de input wordt gereset en de user in het
'Welkom' scherm komt, er mag dan helemaal geen wijziging in de database
aangebracht zijn.
굏교굑굒굓굗굘굔굕굖Discounts
Een leerdoel is het toepassen van het Strategy Pattern. Het laat je verschillende algoritmes (strategieën)
uitwisselen (toevoegen, verwijderen, vervangen) zonder de code die ze gebruikt aan te passen. Elke discount is een
aparte strategie. Hieronder staat een lijst van de discounts die je minimaal moet inbouwen. Hoe je dat moet
inbouwen moet je zelf vormgeven en uitleggen tijdens het assessmentgesprek.
Name Toelichting
T-shirt discount Buy 4, get 1 free
Early bird discount Book date at last 5 months before Festival start date, 15% on the ticket(s)
Group discount Buy 5 tickets or more, 20% on the tickets
Loyalty Membership Card discount 10% on the total price
껳껱껲Unit Tests
Schrijf unit tests om de correcte werking van je WebApp aan te tonen. Probeer volledig te zijn. Bepaal zelf wat in
aanmerking komt voor testen en hoe je dat hebt vormgegeven. Je moet dit uitleggen tijdens het assessmentgesprek.
Denk hierbij aan Mocking, Repository Pattern.
Code coverage
Je moet aantonen dat jouw Unit Tests meer dan 75% code coverage hebben om de relevante delen.
��Taal- en naamgevingseisen
- De GUI is in het Engels of Nederlands.
- De C# code, comments en database-structuur is in het Engels.

Pagina 9 van 10
궸궹궺궻Code Contraints
- De enum ITEMTYPE moet exact de volgende waarden uit de eerste kolom bevatten:
(de tweede kolom bevat voorbeelden, die mag je gebruiken, maar jij weet vast andere Items te bedenken, bovendien
staan er niet genoeg in de tabel)
ItemType Voorbeelden van Items van bepaald type
Camping “veldplek 1 nacht” | “6-pers tipi 2 nachten” |…
Food_and_Drinks “voucher Hamburger deluxe voucher” |…
Parking “autoplek 24 u” | “Premium Parking Pass (48 uur)” | …
Merchandise “t-shirt size L” | “baseball cap”|…
VIPAccess “toegang tot meet & greet zone” | “VIP Backstage Tour” |…
Other “cabaretvoorstelling Joop Klep” | …
- De SEED-data moet minstens bestaan uit:
- 3 ACCOUNTS, waarvan
• 1 x Administrator
• 1 x Customer met ‘Loyalty Card’
• 1 x Customer zonder
- 2 FESTIVALS met minstens 6 maanden tussen begindatums, in de toekomst
- 6 PAKKETTEN(==tickets) 3 per Festival
• 2 x zonder ITEMS
• 2 x met alleen een T-shirt
• 2 x met meerdere ITEMS
- 18 ITEMS dus in totaal 3 ITEMS x 6 ITEMTYPES

Pagina 10 van 10궿귂귃귀귄귅귁Bijlage: Rubrics 