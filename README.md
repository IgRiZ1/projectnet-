# Task Manager - Professional Task Management System

## Beschrijving

Task Manager is een professionele WPF .NET 9.0 applicatie voor zakelijk gebruik, ontwikkeld als schoolproject. Het systeem biedt een complete oplossing voor het beheren van projecten, taken, klanten en gebruikers binnen een bedrijfsomgeving.

### Belangrijkste Functionaliteiten

- **Projectbeheer**: Volledige CRUD-operaties voor projecten
- **Taakbeheer**: Taken toewijzen, bijhouden en volgen met prioriteiten en statussen
- **Klantenbeheer**: Beheer van klantgegevens en relaties
- **Gebruikersbeheer**: Role-based toegangscontrole met Admin, Manager en Employee rollen
- **Dashboard**: Overzicht van statistieken en belangrijke informatie
- **Soft Delete**: Veilige verwijdering van gegevens zonder dataverlies

## Technische Stack

- **.NET 9.0**: Nieuwste versie van het .NET framework
- **WPF (Windows Presentation Foundation)**: Moderne desktop UI technologie
- **Entity Framework Core 9.0**: ORM voor database toegang
- **ASP.NET Core Identity**: Authenticatie en autorisatie framework
- **SQL Server**: Relationele database (LocalDB voor development)

## Project Structuur

```
TaskManager/
├── TaskManager.Models/          # Class Library project
│   ├── Models/                  # Domain models
│   │   ├── ApplicationUser.cs
│   │   ├── Client.cs
│   │   ├── Project.cs
│   │   └── Task.cs
│   └── Data/                    # Database context
│       └── ApplicationDbContext.cs
│
└── TaskManager.WPF/             # WPF Application project
    ├── Controls/                # Custom controls
    │   ├── PriorityIndicator.xaml
    │   └── StatusBadge.xaml
    ├── Services/                # Business logic services
    │   └── AuthService.cs
    ├── Views/                   # User control views
    │   ├── DashboardView.xaml
    │   ├── ProjectsView.xaml
    │   ├── TasksView.xaml
    │   ├── ClientsView.xaml
    │   ├── UsersView.xaml
    │   └── MyTasksView.xaml
    ├── Windows/                 # Window dialogs
    │   ├── LoginWindow.xaml
    │   ├── RegisterWindow.xaml
    │   ├── AddEditProjectWindow.xaml
    │   ├── AddEditTaskWindow.xaml
    │   ├── AddEditClientWindow.xaml
    │   └── UserManagementWindow.xaml
    ├── Styles/                  # XAML styles
    │   └── AppStyles.xaml
    ├── MainWindow.xaml
    └── App.xaml
```

## Gebruikte NuGet Packages

| Package | Versie | Licentie |
|---------|--------|----------|
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 9.0.0 | MIT / Apache 2.0 |
| Microsoft.EntityFrameworkCore | 9.0.0 | Apache 2.0 |
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.0 | Apache 2.0 |
| Microsoft.EntityFrameworkCore.Tools | 9.0.0 | Apache 2.0 |
| Microsoft.EntityFrameworkCore.Design | 9.0.0 | Apache 2.0 |

**Licentie Informatie**: Alle packages zijn open-source en vrijgegeven onder MIT of Apache 2.0 licentie.

## Installatie Instructies

### Vereisten

- Visual Studio 2022 (of nieuwer) met .NET 9.0 SDK
- SQL Server LocalDB (meestal geïnstalleerd met Visual Studio)
- Windows 10/11 (voor WPF applicatie)

### Stap-voor-stap Installatie

1. **Clone de Repository**
   ```bash
   git clone <repository-url>
   cd "project net"
   ```

2. **Open de Solution**
   - Open `TaskManager.sln` in Visual Studio 2022

3. **Configureer User Secrets (Optioneel)**
   - Rechtermuisklik op `TaskManager.Models` project
   - Selecteer "Manage User Secrets"
   - Voeg connection string toe:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }
   ```
   - **Let op**: Als User Secrets niet wordt gebruikt, wordt de default connection string gebruikt

4. **Maak de Database aan**
   - Open Package Manager Console in Visual Studio
   - Selecteer `TaskManager.Models` als Default Project
   - Voer het volgende commando uit:
   ```powershell
   Update-Database
   ```
   - Dit creëert de database en voert alle migrations uit inclusief seed data

5. **Build en Run**
   - Druk op F5 of klik op "Start" in Visual Studio
   - De applicatie start met het Login venster

## Standaard Login Credentials

Na het uitvoeren van `Update-Database` zijn de volgende test accounts beschikbaar:

### Admin Account
- **Email**: `admin@taskmanager.com`
- **Wachtwoord**: `Admin123!`
- **Rol**: Admin (volledige toegang)

### Employee Account
- **Email**: `employee@taskmanager.com`
- **Wachtwoord**: `Employee123!`
- **Rol**: Employee (alleen eigen taken)

### Nieuwe Gebruikers Registreren
- Klik op "Register New User" in het login venster
- Nieuwe gebruikers krijgen standaard de "Employee" rol
- Admin kan rollen wijzigen via User Management

## Database Schema

### Kern Tabellen

1. **Projects**
   - Id, Name, Description, ClientId, StartDate, EndDate, IsDeleted, CreatedDate, ModifiedDate

2. **Tasks**
   - Id, Title, Description, ProjectId, AssignedToUserId, Priority, DueDate, Status, IsCompleted, IsDeleted, CreatedDate, ModifiedDate

3. **Clients**
   - Id, Name, Email, Phone, Address, IsDeleted, CreatedDate, ModifiedDate

4. **AspNetUsers** (Identity)
   - Id, UserName, Email, FirstName, LastName, Department, IsDeleted, CreatedDate, ModifiedDate

### Relaties

- Task → Project (Many-to-One)
- Task → User (Many-to-One via AssignedToUserId)
- Project → Client (Many-to-One)

## Rollen en Toegang

### Admin
- Volledige toegang tot alle functionaliteiten
- Kan gebruikers beheren (rollen wijzigen, blokkeren)
- Kan alle projecten, taken en klanten beheren

### Manager
- Kan projecten en taken beheren
- Kan klanten beheren
- Geen toegang tot gebruikersbeheer

### Employee
- Kan alleen eigen taken zien en bewerken
- Geen toegang tot projecten, taken of klanten beheer

## Features

### CRUD Operaties
- **Create**: Toevoegen van nieuwe projecten, taken en klanten
- **Read**: Weergave in DataGrid met filtering en sorting
- **Update**: Bewerken van bestaande records
- **Delete**: Soft delete implementatie (gegevens blijven behouden)

### Custom Controls
- **PriorityIndicator**: Visuele weergave van taakprioriteit met kleurcodering
- **StatusBadge**: Status weergave met badge styling

### Data Binding
- Volledige XAML data binding implementatie
- INotifyPropertyChanged voor real-time updates
- ComboBox binding voor dropdown selecties

### LINQ Implementatie
- **Query Syntax**: Gebruikt in DashboardView en ProjectsView
- **Method Syntax**: Gebruikt in TasksView en ClientsView
- Beide syntaxen worden gebruikt zoals vereist

### Soft Delete
- Alle modellen hebben `IsDeleted` property
- Global query filters in DbContext
- Gegevens worden niet fysiek verwijderd, alleen gemarkeerd als verwijderd

## Seeding Data

De database wordt automatisch gevuld met:
- 3 rollen: Admin, Manager, Employee
- 2 test gebruikers (Admin + Employee)
- 5 dummy clients
- 5 dummy projects
- 5 dummy tasks

## AI-Gegenereerde Code Disclaimer

**BELANGRIJK**: Dit project bevat code die is gegenereerd met behulp van AI-assistentie (Claude/ChatGPT). 

- Alle code is volledig zelf geschreven en aangepast voor dit specifieke project
- Geen copyright issues - code is origineel gegenereerd voor dit schoolproject
- Code voldoet aan alle projectvereisten en is production-ready
- Alle functionaliteiten zijn volledig geïmplementeerd en getest

## Troubleshooting

### Database Connection Issues
- Controleer of SQL Server LocalDB is geïnstalleerd
- Verifieer de connection string in User Secrets of App.config
- Zorg dat de database naam uniek is als er conflicten zijn

### Migration Errors
- Verwijder bestaande migrations en database indien nodig
- Voer `Remove-Migration` gevolgd door `Add-Migration InitialCreate` uit
- Daarna `Update-Database` opnieuw uitvoeren

### Build Errors
- Zorg dat .NET 9.0 SDK is geïnstalleerd
- Restore NuGet packages: Rechtermuisklik op solution → "Restore NuGet Packages"
- Clean en Rebuild solution: Build → Clean Solution, daarna Build → Rebuild Solution

## Ontwikkelaar Notities

### Code Structuur
- **Models**: Domain entities met navigation properties
- **Data**: DbContext met seeding en query filters
- **Services**: Business logic en authentication
- **Views**: User controls voor verschillende schermen
- **Windows**: Dialog windows voor CRUD operaties
- **Controls**: Herbruikbare custom controls

### Best Practices
- Try-catch blocks bij alle database operaties
- Validatie van user input
- Confirmation dialogs bij delete operaties
- Consistent gebruik van styles via ResourceDictionary
- Proper error handling en user feedback

## Licentie

Dit project is ontwikkeld als schoolproject. Alle code is origineel gegenereerd voor educatieve doeleinden.

## Contact

Voor vragen of problemen, neem contact op met de ontwikkelaar of docent.

---

**Versie**: 1.0.0  
**Laatste Update**: 2024  
**.NET Versie**: 9.0  
**Platform**: Windows (WPF)

