# UserApi CRUD - ASP.NET Core Web API

A comprehensive RESTful API built with **ASP.NET Core 8.0** and **Entity Framework Core**, providing CRUD operations for Users and Products with SQLite database integration.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Installation & Setup](#installation--setup)
- [Database Migrations](#database-migrations)
- [Running the Application](#running-the-application)
- [API Endpoints](#api-endpoints)
- [Development Commands](#development-commands)
- [Testing](#testing)
- [Troubleshooting](#troubleshooting)

---

## 🎯 Overview

This project is a production-ready ASP.NET Core Web API that demonstrates:
- RESTful API design patterns
- Entity Framework Core with SQLite
- Database migrations
- Custom middleware implementation
- Swagger/OpenAPI documentation
- Asynchronous programming
- Data validation and annotations

## ✨ Features

- ✅ **Complete CRUD Operations** for Users and Products
- ✅ **Entity Framework Core** with Code-First approach
- ✅ **SQLite Database** for lightweight data persistence
- ✅ **Swagger UI** for interactive API documentation
- ✅ **Request Logging Middleware** for monitoring
- ✅ **Data Validation** with Data Annotations
- ✅ **Async/Await** patterns for optimal performance
- ✅ **RESTful** design principles

## 🛠️ Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET | 8.0 | Runtime Framework |
| ASP.NET Core | 8.0 | Web API Framework |
| Entity Framework Core | 9.0.9 | ORM for Database |
| SQLite | - | Database Provider |
| Swashbuckle | 6.6.2 | API Documentation |
| C# | 12.0 | Programming Language |

## 📁 Project Structure

```
UserApiCRUD/
│
├── Controllers/
│   ├── UsersController.cs          # User CRUD endpoints
│   └── ProductsController.cs       # Product CRUD endpoints
│
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext
│
├── Models/
│   ├── User.cs                     # User entity model
│   └── Product.cs                  # Product entity model
│
├── Middlewares/
│   └── RequestLoggingMiddleware.cs # Custom logging middleware
│
├── Migrations/                      # EF Core migration files
│   ├── 20251014074731_InitialCreate.cs
│   ├── 20251014131242_AddProductTable.cs
│   └── AppDbContextModelSnapshot.cs
│
├── Properties/
│   └── launchSettings.json         # Launch configuration
│
├── appsettings.json                # Application configuration
├── appsettings.Development.json    # Development settings
├── Program.cs                      # Application entry point
├── UserApi.csproj                  # Project file
├── .gitignore                      # Git ignore rules
└── users.db                        # SQLite database file
```

## 📦 Prerequisites

Before running this project, ensure you have:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (Visual Studio 2022, VS Code, or Rider)
- Basic knowledge of REST APIs and C#

**Verify Installation:**
```bash
dotnet --version
```

## 🚀 Installation & Setup

### 1. Clone or Navigate to the Project
```bash
cd E:\.net\UserApiCRUD
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Build the Project
```bash
dotnet build
```

### 4. Apply Database Migrations
```bash
dotnet ef database update
```

If migrations don't exist, create them:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📂 Version Control

### Git Setup

The project includes a comprehensive `.gitignore` file that excludes:
- Build artifacts (`bin/`, `obj/`)
- User-specific files (`.vs/`, `.vscode/`, `.idea/`)
- **Database files** (`*.db`, `*.db-shm`, `*.db-wal`)
- NuGet packages
- Publish outputs
- Logs and temporary files

### Initialize Git Repository

```bash
# Initialize repository
git init

# Add files
git add .

# Commit
git commit -m "Initial commit"

# Add remote (if using GitHub/Azure DevOps)
git remote add origin <your-repository-url>
git push -u origin main
```

**Note:** Database files (`users.db`) are ignored by default. This is intentional as database content should be managed through migrations, not version control.

---

## 🗄️ Database Migrations

### Entity Framework Core CLI Commands

#### Install EF Core Tools (First Time Only)
```bash
dotnet tool install --global dotnet-ef
```

#### Verify EF Core Tools Installation
```bash
dotnet ef --version
```

#### Update EF Core Tools
```bash
dotnet tool update --global dotnet-ef
```

---

### 📝 Creating Migrations

#### Create a New Migration
```bash
dotnet ef migrations add <MigrationName>
```

**Examples:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef migrations add AddProductTable
dotnet ef migrations add AddUserEmailIndex
```

#### Create Migration with Specific Startup Project
```bash
dotnet ef migrations add <MigrationName> --project UserApi.csproj
```

#### Create Migration with Output Directory
```bash
dotnet ef migrations add <MigrationName> --output-dir Migrations
```

---

### 🔄 Applying Migrations

#### Apply All Pending Migrations
```bash
dotnet ef database update
```

#### Apply to a Specific Migration
```bash
dotnet ef database update <MigrationName>
```

#### Rollback to Previous Migration
```bash
dotnet ef database update <PreviousMigrationName>
```

#### Rollback All Migrations (Reset Database)
```bash
dotnet ef database update 0
```

---

### 🔍 Migration Information

#### List All Migrations
```bash
dotnet ef migrations list
```

#### View Migration Details (SQL Script)
```bash
dotnet ef migrations script
```

#### Generate SQL Script for Specific Migration
```bash
dotnet ef migrations script <FromMigration> <ToMigration>
```

**Example:**
```bash
dotnet ef migrations script InitialCreate AddProductTable
```

#### Generate SQL Script for All Migrations
```bash
dotnet ef migrations script --output migration.sql
```

---

### ❌ Removing Migrations

#### Remove Last Migration (If Not Applied)
```bash
dotnet ef migrations remove
```

#### Force Remove Last Migration
```bash
dotnet ef migrations remove --force
```

**⚠️ Warning:** Only remove migrations that haven't been applied to production!

---

### 🗑️ Database Management

#### Drop Database
```bash
dotnet ef database drop
```

#### Drop Database Without Confirmation
```bash
dotnet ef database drop --force
```

#### Recreate Database from Scratch
```bash
dotnet ef database drop --force
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 📊 DbContext Information

#### View DbContext Information
```bash
dotnet ef dbcontext info
```

#### List All DbContexts
```bash
dotnet ef dbcontext list
```

#### Generate DbContext and Models from Existing Database (Scaffold)
```bash
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --context-dir Data
```

---

## ▶️ Running the Application

### Development Mode
```bash
dotnet run
```

### Watch Mode (Auto-reload on file changes)
```bash
dotnet watch run
```

### Production Mode
```bash
dotnet run --configuration Release
```

### Specify Different Port
```bash
dotnet run --urls "https://localhost:5001;http://localhost:5000"
```

**Default URLs:**
- HTTPS: `https://localhost:7148`
- HTTP: `http://localhost:5283`
- Swagger UI: `https://localhost:7148/swagger`

---

## 🔌 API Endpoints

### 👤 Users API

| Method | Endpoint | Description | Request Body |
|--------|----------|-------------|--------------|
| `GET` | `/api/users` | Get all users | - |
| `GET` | `/api/users/{id}` | Get user by ID | - |
| `POST` | `/api/users` | Create new user | User JSON |
| `PUT` | `/api/users/{id}` | Update user | User JSON |
| `DELETE` | `/api/users/{id}` | Delete user | - |

**User Model:**
```json
{
  "id": 0,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phone": "+1234567890",
  "createdAt": "2025-10-26T00:00:00Z"
}
```

**Example Requests:**

**Create User (POST):**
```bash
curl -X POST https://localhost:7148/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john.doe@example.com",
    "phone": "+1234567890"
  }'
```

**Get All Users (GET):**
```bash
curl https://localhost:7148/api/users
```

**Update User (PUT):**
```bash
curl -X PUT https://localhost:7148/api/users/1 \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "John Updated",
    "email": "john.updated@example.com",
    "phone": "+1234567890"
  }'
```

**Delete User (DELETE):**
```bash
curl -X DELETE https://localhost:7148/api/users/1
```

---

### 📦 Products API

| Method | Endpoint | Description | Request Body |
|--------|----------|-------------|--------------|
| `GET` | `/api/products` | Get all products | - |
| `GET` | `/api/products/{id}` | Get product by ID | - |
| `POST` | `/api/products` | Create new product | Product JSON |
| `PUT` | `/api/products/{id}` | Update product | Product JSON |
| `DELETE` | `/api/products/{id}` | Delete product | - |

**Product Model:**
```json
{
  "id": 0,
  "name": "Sample Product",
  "description": "Product description",
  "price": 99.99,
  "stock": 100,
  "createdAt": "2025-10-26T00:00:00Z"
}
```

**Example Requests:**

**Create Product (POST):**
```bash
curl -X POST https://localhost:7148/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "description": "High-performance laptop",
    "price": 1299.99,
    "stock": 50
  }'
```

---

## 🧑‍💻 Development Commands

### Build Commands

```bash
# Clean build artifacts
dotnet clean

# Build in Debug mode
dotnet build

# Build in Release mode
dotnet build --configuration Release

# Build with verbose output
dotnet build --verbosity detailed
```

### Project Management

```bash
# Add a new NuGet package
dotnet add package <PackageName>

# Example: Add a logging package
dotnet add package Serilog.AspNetCore

# Remove a package
dotnet remove package <PackageName>

# List installed packages
dotnet list package

# Update packages
dotnet restore --force
```

### Code Formatting

```bash
# Format code
dotnet format

# Format and verify
dotnet format --verify-no-changes
```

### Publishing

```bash
# Publish for deployment
dotnet publish --configuration Release --output ./publish

# Publish self-contained (includes runtime)
dotnet publish --configuration Release --self-contained --runtime win-x64 --output ./publish

# Publish as single file
dotnet publish --configuration Release --runtime win-x64 --self-contained --output ./publish -p:PublishSingleFile=true
```

---

## 🧪 Testing

### Using Swagger UI

1. Run the application:
   ```bash
   dotnet run
   ```

2. Open your browser and navigate to:
   ```
   https://localhost:7148/swagger
   ```

3. Use the interactive UI to test all endpoints

### Using PowerShell (Windows)

**Get All Users:**
```powershell
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Get
```

**Create User:**
```powershell
$body = @{
    name = "Jane Doe"
    email = "jane@example.com"
    phone = "+1987654321"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Post -Body $body -ContentType "application/json"
```

### Using HTTP File

The project includes `UserApi.http` file. If using Visual Studio or VS Code with REST Client extension:

1. Open `UserApi.http`
2. Click "Send Request" above each HTTP request

---

## 🐛 Troubleshooting

### Issue: EF Core Tools Not Found

**Solution:**
```bash
dotnet tool install --global dotnet-ef
```

### Issue: Migration Fails

**Solution:**
```bash
# Remove last migration
dotnet ef migrations remove

# Recreate migration
dotnet ef migrations add <MigrationName>

# Apply migration
dotnet ef database update
```

### Issue: Port Already in Use

**Solution:**
Edit `Properties/launchSettings.json` and change the port numbers.

### Issue: Database Locked

**Solution:**
```bash
# Stop the application
# Delete users.db and users.db-shm, users.db-wal files
# Recreate database
dotnet ef database update
```

### Issue: Package Restore Fails

**Solution:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore
```

---

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core)
- [RESTful API Design Best Practices](https://docs.microsoft.com/azure/architecture/best-practices/api-design)
- [Swagger Documentation](https://swagger.io/docs/)

---

## 📝 Common Workflow

### Starting Development

```bash
# 1. Restore packages
dotnet restore

# 2. Build project
dotnet build

# 3. Update database
dotnet ef database update

# 4. Run with auto-reload
dotnet watch run
```

### Adding a New Model

```bash
# 1. Create the model class in Models folder
# 2. Add DbSet to AppDbContext.cs
# 3. Create migration
dotnet ef migrations add Add<ModelName>Table

# 4. Apply migration
dotnet ef database update

# 5. Create controller
# 6. Test endpoints
```

### Deploying to Production

```bash
# 1. Update appsettings.json for production
# 2. Build in Release mode
dotnet build --configuration Release

# 3. Publish
dotnet publish --configuration Release --output ./publish

# 4. Copy published files to server
# 5. Run on server
dotnet UserApi.dll
```

---

## 📄 License

This project is created for educational and demonstration purposes.

---

## 👨‍💻 Author

Developed as a demonstration of ASP.NET Core Web API best practices.

---

## 🎉 Getting Help

If you encounter any issues:

1. Check the [Troubleshooting](#troubleshooting) section
2. Review the [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
3. Check [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core)

---

**Happy Coding! 🚀**

