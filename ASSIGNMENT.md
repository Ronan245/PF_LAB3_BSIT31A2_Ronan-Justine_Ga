# PF_LAB3 Assignment: Greed Island Card Collection

## 📋 Assignment Overview

This assignment demonstrates the implementation of a complete ASP.NET Core MVC web application with CRUD operations and a custom theme. Students will create a card collection system inspired by the Hunter x Hunter anime series with open access for all users.

## 🎯 Learning Objectives

By completing this assignment, students will demonstrate proficiency in:

1. **MVC Architecture**: Proper separation of concerns using Model-View-Controller pattern
2. **Entity Framework Core**: Database operations using single database context
3. **Razor Views**: Dynamic HTML generation with server-side rendering
4. **Bootstrap & CSS**: Responsive web design and custom theming
5. **Form Validation**: Client and server-side data validation
6. **Security**: CSRF protection and data sanitization

## 📊 Grading Criteria (Total: 100 Points)

### 1. Project Setup & Configuration (15 points)

- [ ] **NuGet Packages (3 points)**
  - [ ] Entity Framework Core packages installed
  - [ ] Identity packages installed
  - [ ] All required dependencies properly configured

- [ ] **Database Contexts (6 points)**
  - [ ] ApplicationDbContext properly configured for Identity
  - [ ] GreedDbContext properly configured for card data
  - [ ] Connection strings correctly set in appsettings.json

- [ ] **Program.cs Configuration (6 points)**
  - [ ] Services properly registered
  - [ ] Identity configured with appropriate options
  - [ ] Database contexts registered with DI container
  - [ ] Authentication middleware properly configured

### 2. Card Model Implementation (15 points)

- [ ] **Model Properties (8 points)**
  - [ ] All required properties present (Name, Rarity, Character, etc.)
  - [ ] Appropriate data types used
  - [ ] Data annotations for validation
  - [ ] Navigation properties for relationships

- [ ] **Validation Attributes (4 points)**
  - [ ] Required field validations
  - [ ] String length limitations
  - [ ] Range validations for numeric fields
  - [ ] Custom validation where appropriate

- [ ] **Database Configuration (3 points)**
  - [ ] Model properly configured in GreedDbContext
  - [ ] Unique constraints applied where needed
  - [ ] Seed data provided for testing

### 3. CardsController Implementation (20 points)

- [ ] **CRUD Operations (12 points)**
  - [ ] Index action (display all cards) - 3 points
  - [ ] Details action (show card details) - 2 points
  - [ ] Create actions (GET/POST) - 3 points
  - [ ] Edit actions (GET/POST) - 2 points
  - [ ] Delete actions (GET/POST) - 2 points

- [ ] **Authorization & Security (5 points)**
  - [ ] Proper authentication requirements
  - [ ] Ownership verification for edit/delete
  - [ ] Anti-forgery token validation
  - [ ] Input sanitization and validation

- [ ] **Error Handling (3 points)**
  - [ ] Proper error responses for invalid requests
  - [ ] User-friendly error messages
  - [ ] Graceful handling of edge cases

### 4. View Templates Implementation (25 points)

Each view template must include detailed TODO comments and proper implementation:

- [ ] **Index View (5 points)**
  - [ ] Responsive card grid layout
  - [ ] Authentication-based conditional rendering
  - [ ] Proper card information display
  - [ ] Action buttons with correct authorization

- [ ] **Details View (5 points)**
  - [ ] Complete card information display
  - [ ] Professional card-like styling
  - [ ] Conditional action buttons
  - [ ] Proper image handling

- [ ] **Create View (5 points)**
  - [ ] Complete form with all card properties
  - [ ] Form validation (client & server-side)
  - [ ] User-friendly input controls
  - [ ] Proper form submission handling

- [ ] **Edit View (5 points)**
  - [ ] Pre-populated form fields
  - [ ] Change tracking and visual indicators
  - [ ] Proper hidden field management
  - [ ] Confirmation before navigation

- [ ] **Delete View (5 points)**
  - [ ] Clear confirmation display
  - [ ] Complete card information review
  - [ ] Safety measures (confirmation prompts)
  - [ ] Proper form submission for deletion

### 5. Greed Island Theme & Styling (15 points)

- [ ] **Navigation Theme (5 points)**
  - [ ] Custom Greed Island-inspired navigation bar
  - [ ] Proper authentication links
  - [ ] Responsive mobile navigation
  - [ ] Consistent styling across all pages

- [ ] **Home Page Design (5 points)**
  - [ ] Hero section with compelling call-to-action
  - [ ] Feature highlights section
  - [ ] Statistics or achievements display
  - [ ] Responsive layout and animations

- [ ] **Card Styling (5 points)**
  - [ ] Trading card-like appearance
  - [ ] Rarity-based color coding
  - [ ] Hover effects and animations
  - [ ] Consistent styling across all card views

### 6. Authentication & Authorization (10 points)

- [ ] **Identity Integration (4 points)**
  - [ ] User registration functionality
  - [ ] Login/logout functionality
  - [ ] Profile management
  - [ ] Session handling

- [ ] **Authorization Logic (4 points)**
  - [ ] Protected routes for authenticated users
  - [ ] Ownership-based permissions
  - [ ] Admin role support (if implemented)
  - [ ] Proper access control throughout application

- [ ] **Security Implementation (2 points)**
  - [ ] CSRF protection on forms
  - [ ] Secure password policies
  - [ ] Proper error handling for auth failures

## ✅ Student Completion Checklist

### Pre-Submission Checklist

- [ ] **Code Quality**
  - [ ] All TODO comments have been addressed
  - [ ] Code is properly formatted and commented
  - [ ] No compilation errors or warnings
  - [ ] Consistent naming conventions used

- [ ] **Testing**
  - [ ] Application runs without errors
  - [ ] All CRUD operations work correctly
  - [ ] Authentication flow tested thoroughly
  - [ ] Responsive design tested on different screen sizes
  - [ ] Form validation tested with invalid data

- [ ] **Documentation**
  - [ ] README.md is complete and accurate
  - [ ] All installation steps verified
  - [ ] Screenshots or demo video prepared (optional)

### Database Migration Commands

Ensure these commands run successfully:

```bash
# For Identity Database
dotnet ef migrations add InitialCreate --context ApplicationDbContext
dotnet ef database update --context ApplicationDbContext

# For Cards Database  
dotnet ef migrations add GreedDbInitial --context GreedDbContext
dotnet ef database update --context GreedDbContext
```

### Required Functionality Verification

- [ ] **Anonymous Users Can:**
  - [ ] View home page
  - [ ] Browse card collection
  - [ ] View individual card details
  - [ ] Access registration and login pages

- [ ] **Authenticated Users Can:**
  - [ ] Create new cards
  - [ ] Edit any cards
  - [ ] Delete any cards
  - [ ] Access user profile management

- [ ] **System Properly:**
  - [ ] Validates all form inputs
  - [ ] Prevents unauthorized access
  - [ ] Handles errors gracefully
  - [ ] Maintains user sessions
  - [ ] Protects against common attacks

## 📝 Submission Requirements

1. **Source Code**
   - Complete Visual Studio solution
   - All source files including Models, Views, Controllers
   - Configuration files (appsettings.json, Program.cs)

2. **Database**
   - Migration files for both contexts
   - Seeded data for demonstration

3. **Documentation**
   - Completed README.md with setup instructions
   - This ASSIGNMENT.md with all checkboxes marked
   - Any additional documentation or notes

4. **Optional Enhancements (Bonus Points)**
   - [ ] Image upload functionality instead of just URLs
   - [ ] Advanced search and filtering features
   - [ ] Card favorites or wishlist system
   - [ ] User profiles with card collection statistics
   - [ ] Additional Hunter x Hunter themed features

## 🔍 Common Issues and Solutions

### Setup Issues
- **Migration Errors**: Ensure both contexts are properly configured
- **Package Issues**: Run `dotnet restore` to fix missing dependencies
- **Database Issues**: Check connection strings and LocalDB installation

### Development Issues
- **Authentication Problems**: Verify Identity configuration in Program.cs
- **View Errors**: Check model binding and view model types
- **Styling Issues**: Ensure Bootstrap and Font Awesome CDNs are accessible

### Testing Issues
- **CRUD Operations**: Test with valid and invalid data
- **Authorization**: Test with different user roles and ownership scenarios
- **Responsive Design**: Test on multiple screen sizes and devices

## 📈 Grade Breakdown

| Component | Points | Student Score |
|-----------|--------|---------------|
| Project Setup & Configuration | 15 | ___/15 |
| Card Model Implementation | 15 | ___/15 |
| CardsController Implementation | 20 | ___/20 |
| View Templates Implementation | 25 | ___/25 |
| Greed Island Theme & Styling | 15 | ___/15 |
| Authentication & Authorization | 10 | ___/10 |
| **Total** | **100** | **___/100** |

### Bonus Opportunities (+10 points maximum)
- [ ] Advanced features implementation (+1-5 points)
- [ ] Exceptional UI/UX design (+1-3 points)
- [ ] Code quality and documentation (+1-2 points)

## 📞 Getting Help

If you encounter issues during development:

1. **Review the TODO comments** in each view file for specific guidance
2. **Check the README.md** for setup and troubleshooting information
3. **Consult ASP.NET Core documentation** for framework-specific questions
4. **Use debugging tools** in Visual Studio to identify runtime issues
5. **Ask for help** during lab hours or office hours

## 🎉 Success Tips

1. **Start Early**: Don't wait until the last minute
2. **Test Frequently**: Run and test your code after each major change
3. **Read Instructions**: Pay attention to TODO comments and requirements
4. **Focus on Basics**: Ensure core functionality works before adding enhancements
5. **Document Everything**: Keep track of your progress and any issues encountered

---

**Remember**: This assignment is designed to demonstrate your understanding of ASP.NET Core MVC, Entity Framework, and web development best practices. Take your time to implement each feature properly and don't hesitate to ask for help when needed.

**Good luck, and happy coding! 🚀**