# PF_LAB3: Greed Island Card Collection

A web application built with ASP.NET Core MVC that allows users to create, manage, and explore a collection of cards inspired by the Hunter x Hunter anime series' Greed Island game.

## 🎯 Project Overview

This application implements a complete card management system featuring:
- Full CRUD operations for Greed Island cards
- No authentication required - open access for all users
- Hunter x Hunter themed UI with responsive design
- Card rarity system (SS, S, A, B, C)
- Multiple card types (Spell, Item, Weapon, Armor, etc.)
- Image support for card artwork

## 🏗️ Architecture

The application follows the **MVC (Model-View-Controller)** design pattern:

- **Models**: Data entities and business logic
- **Views**: User interface templates with Razor syntax
- **Controllers**: Handle HTTP requests and coordinate between models and views

### Database Architecture

The application uses **one database context**:

1. **GreedDbContext**: Manages card data and relationships

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server LocalDB (or SQL Server)
- Visual Studio 2022 or Visual Studio Code
- Git for version control

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd PF_LAB3_BSIT31A2_Ronan_Justine_Ga
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection strings** (if needed)
   
   Edit `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "ApplicationConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandAuth;Trusted_Connection=true;MultipleActiveResultSets=true",
       "GreedConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandCards;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Create and run database migrations**

   For Identity database:
   ```bash
   dotnet ef migrations add InitialCreate --context ApplicationDbContext
   dotnet ef database update --context ApplicationDbContext
   ```

   For Cards database:
   ```bash
   dotnet ef migrations add GreedDbInitial --context GreedDbContext
   dotnet ef database update --context GreedDbContext
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   
   Open your browser and navigate to `https://localhost:7XXX` (port will be shown in console)

## 📁 Project Structure

```
PF_LAB3_BSIT31A2_Ronan_Justine_Ga/
├── Controllers/
│   ├── HomeController.cs          # Home page controller
│   └── CardsController.cs         # CRUD operations for cards
├── Data/
│   ├── ApplicationDbContext.cs   # Identity database context
│   └── GreedDbContext.cs         # Cards database context
├── Models/
│   ├── Card.cs                   # Card data model
│   └── ErrorViewModel.cs         # Error handling model
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml          # Home page view
│   │   └── Privacy.cshtml        # Privacy policy view
│   ├── Cards/
│   │   ├── Index.cshtml          # Cards collection view
│   │   ├── Details.cshtml        # Card details view
│   │   ├── Create.cshtml         # Create new card form
│   │   ├── Edit.cshtml           # Edit card form
│   │   └── Delete.cshtml         # Delete confirmation view
│   └── Shared/
│       ├── _Layout.cshtml        # Main layout template
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── images/cards/             # Card image storage
│   ├── css/                      # Custom stylesheets
│   └── js/                       # JavaScript files
├── appsettings.json              # Configuration settings
├── Program.cs                    # Application startup
└── README.md                     # This file
```

## 🎮 Features

### Card Management
- **Create**: Add new Greed Island cards with all properties
- **Read**: View all cards in a responsive grid layout
- **Update**: Edit existing cards (open access)
- **Delete**: Remove cards with confirmation (open access)

### Card Properties
- **Name**: Unique card name
- **Character**: Associated Hunter x Hunter character
- **Rarity**: SS (Extremely Rare) to C (Common)
- **Type**: Spell, Item, Weapon, Armor, Tool, Food, Other
- **Card Number**: Unique identifier (1-999)
- **Description**: Detailed card background and lore
- **Effect**: Magical or functional effect description
- **Image URL**: Optional card artwork

### UI/UX Features
- **Hunter x Hunter Theme**: Authentic Greed Island styling
- **Responsive Design**: Works on desktop, tablet, and mobile
- **Interactive Elements**: Hover effects, animations, transitions
- **Form Validation**: Client and server-side validation
- **Error Handling**: User-friendly error messages

## 💾 Database Schema

### GreedDbContext Tables

**Cards Table**:
```sql
CREATE TABLE Cards (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Rarity NVARCHAR(50) NOT NULL,
    Character NVARCHAR(50) NOT NULL,
    ImageUrl NVARCHAR(500),
    Description NVARCHAR(500),
    CardNumber INT NOT NULL UNIQUE,
    Type NVARCHAR(50) NOT NULL,
    Effect NVARCHAR(200),
    DateCreated DATETIME2 NOT NULL,
    UserId NVARCHAR(450)
);
```

## 🔧 Configuration

### Key Configuration Files

1. **appsettings.json**: Database connections, logging settings
2. **Program.cs**: Service registration, middleware configuration
3. **_Layout.cshtml**: Global HTML structure and navigation

### Important Settings

- **Database Provider**: SQL Server for card data storage
- **No Authentication**: Open access for all users
- **CSRF Protection**: Anti-forgery tokens on forms

## 🎨 Theming and Styling

The application features a custom **Greed Island theme** inspired by Hunter x Hunter:

- **Primary Colors**: Gold (#DAA520), Dark Goldenrod (#B8860B)
- **Secondary Colors**: Light Goldenrod (#F0E68C), Gold (#FFD700)
- **Cards**: Styled to resemble actual Greed Island trading cards
- **Typography**: Bold, fantasy-inspired fonts with text shadows
- **Animations**: Smooth transitions, hover effects, and micro-interactions

### Custom CSS Classes
- `.greed-island-card`: Main card styling
- `.greed-island-navbar`: Navigation theme
- `.greed-island-form-card`: Form styling
- `.hero-section`: Home page banner
- `.feature-card`: Feature highlights

## 🔒 Security Features

- **CSRF Protection**: Anti-forgery tokens on all forms
- **SQL Injection Prevention**: Entity Framework parameterized queries
- **XSS Protection**: Automatic HTML encoding
- **Authentication Required**: Protected routes for sensitive operations
- **Authorization Checks**: Ownership verification for card operations

## 🧪 Testing the Application

### Manual Testing Checklist

1. **Authentication Testing**
   - [ ] User registration
   - [ ] User login/logout
   - [ ] Protected route access

2. **Card Operations**
   - [ ] View cards collection
   - [ ] Create new card
   - [ ] Edit existing cards
   - [ ] Delete existing cards
   - [ ] View card details

3. **Validation Testing**
   - [ ] Submit forms with invalid data
   - [ ] Test required field validation
   - [ ] Test field length limits
   - [ ] Test unique card number constraint

4. **UI/UX Testing**
   - [ ] Test responsive design on different screen sizes
   - [ ] Verify theme consistency across pages
   - [ ] Check navigation functionality
   - [ ] Test interactive elements

### Sample Test Data

The application includes seeded data with three sample cards:
1. **Angel's Breath** (SS Rarity, Spell) - Card #1
2. **Sword of Truth** (S Rarity, Item) - Card #2  
3. **Magnetic Force** (A Rarity, Spell) - Card #3

## 🐛 Troubleshooting

### Common Issues

1. **Database Connection Errors**
   - Verify LocalDB is installed and running
   - Check connection strings in appsettings.json
   - Ensure migrations have been applied

2. **Missing Bootstrap/Font Awesome Icons**
   - Check internet connection for CDN resources
   - Verify CDN links in _Layout.cshtml

3. **Identity Pages Not Found**
   - Ensure Identity is properly scaffolded
   - Check Identity configuration in Program.cs

4. **Card Images Not Displaying**
   - Verify image URLs are accessible
   - Check wwwroot/images directory permissions

### Development Tips

- Use browser developer tools to debug client-side issues
- Check the console output for server-side errors
- Use Entity Framework logging to debug database issues
- Test with different browsers for compatibility

## 📚 Learning Resources

- [ASP.NET Core MVC Documentation](https://docs.microsoft.com/en-us/aspnet/core/mvc/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Identity Documentation](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.0/)
- [Font Awesome Icons](https://fontawesome.com/icons)

## 🤝 Contributing

This is an academic project for educational purposes. For improvements or bug fixes:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is created for educational purposes as part of PF_LAB3 assignment.

## 📞 Support

If you encounter any issues or have questions about the application:

1. Check the troubleshooting section above
2. Review the code comments and TODO instructions in views
3. Consult the ASP.NET Core documentation
4. Reach out to your instructor or teaching assistant

---

**Happy Hunting! Welcome to Greed Island! 🎮✨**