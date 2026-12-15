# Hotel System

## Projecktbeskrivning

Hotel System är ett C# bserat system för hotellhantering. Systemet använder för att hantera kunder, rum, bokningar och recensioner. Informationen lagrar i en MariaDB database.


## Tekniker

- C#
- .NET 10
- MariaDB
- MySqlConnector
- SQL
- Git Och GitHub
- xUnit För enhetstester


## Projektstruktur

Projektet har olika mappar:

- `Models` – Representerar systemets data.
- `Repositories` – Hanterar kommunikationen med databasen.
- `Services` – Innehåller affärslogik och validering.
- `Database` – Hanterar databasanslutningen.
- `HotelSystem.Tests` – Innehåller enhetstester.


## Databasdesign

Databasen består av fem tabeller:

- `Customer` – Lagrar kundinformation.
- `RoomType` – Lagrar rumstyper, priser och kapacitet.
- `Room` – Lagrar information om hotellrum.
- `Booking` – Lagrar bokningar och bokningsstatus.
- `Review` – Lagrar kundernas recensioner.

Tabellerna är kopplade med primärnycklar och främmande nycklar.

Se `DatabaseDiagram.png` för databasens ER-diagram.


## Funktioner

- Hantera kunder (skapa, visa, uppdatera och ta bort).
- Hantera rum och rumstyper.
- Skapa och hantera bokningar.
- Kontrollera rummens tillgänglighet och kapacitet.
- Hantera incheckning och utcheckning.
- Hantera kundrecensioner.
- Validera inmatade uppgifter.


## Installation och körning

1. Klona projektet från GitHub.
2. Installera .NET 10 SDK.
3. Installera och konfigurera MariaDB.
4. Ange miljövariabeln `HOTELSYSTEM_CONNECTION` med databasens anslutningssträng.
5. Kör projektet med:

`dotnet run`

Kör enhetstesterna med:

`dotnet test .\HotelSystem.Tests\HotelSystem.Tests.csproj`


## Designbeslut

Projektet använder en lagerindelad arkitektur för att separera olika ansvarsområden.

- Repository Pattern använder för att separera databasåtkomst från affärslogik.
- Interfaces använder för att minska beroenden mellan klasser.
- Services ansvarar för affärsregler och validering.
- SQL-parametrar använder för att skydda mot SQL-injektion.
- Asynkrona metoder använder för databasoperationer.

Dessa val gör koden mer strukturerad, testbar och lättare att underhålla.


## Tester

Projektet innehåller enhetstester med xUnit.

Jag har gjort två tester:

- Kontroll att ett ogiltigt betyg avvisa.
- Kontroll att en tom recension avvisa.

Båda testerna har körts och fungerar.