# Commands Cheat Sheet - UserApi CRUD

Quick reference for all commonly used commands in this project.

## 🚀 Quick Start

```bash
# 1. Restore packages
dotnet restore

# 2. Build project
dotnet build

# 3. Update database
dotnet ef database update

# 4. Run application
dotnet run

# 5. Open Swagger
# Navigate to: https://localhost:7148/swagger
```

---

## 📦 Project Management

### Basic Commands

```bash
# Restore NuGet packages
dotnet restore

# Clean build artifacts
dotnet clean

# Build project (Debug)
dotnet build

# Build project (Release)
dotnet build --configuration Release

# Run application
dotnet run

# Run with auto-reload on file changes
dotnet watch run

# Run in production mode
dotnet run --configuration Release
```

### Package Management

```bash
# Add package
dotnet add package <PackageName>

# Add specific version
dotnet add package <PackageName> --version 1.2.3

# Remove package
dotnet remove package <PackageName>

# List installed packages
dotnet list package

# Update packages
dotnet restore --force
```

---

## 🗄️ Entity Framework Core

### EF Tools Installation

```bash
# Install EF Core tools globally (one-time)
dotnet tool install --global dotnet-ef

# Update EF Core tools
dotnet tool update --global dotnet-ef

# Check version
dotnet ef --version
```

### Migrations

```bash
# Create new migration
dotnet ef migrations add <MigrationName>

# Apply all pending migrations
dotnet ef database update

# Apply to specific migration
dotnet ef database update <MigrationName>

# Rollback to previous migration
dotnet ef database update <PreviousMigrationName>

# Rollback all migrations
dotnet ef database update 0

# List all migrations
dotnet ef migrations list

# Remove last migration (not applied)
dotnet ef migrations remove

# Force remove migration
dotnet ef migrations remove --force
```

### Migration Examples

```bash
# Initial database setup
dotnet ef migrations add InitialCreate
dotnet ef database update

# Add new table
dotnet ef migrations add AddProductTable
dotnet ef database update

# Add column to existing table
dotnet ef migrations add AddPhoneToUser
dotnet ef database update

# Create index
dotnet ef migrations add AddEmailIndex
dotnet ef database update
```

### Database Management

```bash
# View database info
dotnet ef dbcontext info

# List all DbContexts
dotnet ef dbcontext list

# Drop database
dotnet ef database drop

# Drop database without prompt
dotnet ef database drop --force

# Complete database reset
dotnet ef database drop --force
dotnet ef database update
```

### Generate SQL Scripts

```bash
# Generate SQL for all migrations
dotnet ef migrations script

# Generate SQL for specific range
dotnet ef migrations script <FromMigration> <ToMigration>

# Save to file
dotnet ef migrations script --output migration.sql

# Generate idempotent script (production-safe)
dotnet ef migrations script --idempotent --output deploy.sql
```

### Scaffolding (Reverse Engineering)

```bash
# Scaffold from existing SQLite database
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models

# With context in separate folder
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --context-dir Data

# Scaffold specific tables
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --table Users --table Products

# Force overwrite
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --force
```

---

## 🔨 Build & Publish

### Building

```bash
# Build Debug
dotnet build

# Build Release
dotnet build --configuration Release

# Build with verbose output
dotnet build --verbosity detailed

# Build specific project
dotnet build UserApi.csproj
```

### Publishing

```bash
# Publish to folder
dotnet publish --configuration Release --output ./publish

# Self-contained (includes runtime)
dotnet publish --configuration Release --self-contained --runtime win-x64 --output ./publish

# Single file executable
dotnet publish --configuration Release --runtime win-x64 --self-contained --output ./publish -p:PublishSingleFile=true

# Framework-dependent (requires .NET runtime on target)
dotnet publish --configuration Release --runtime win-x64 --output ./publish

# Publish for Linux
dotnet publish --configuration Release --runtime linux-x64 --output ./publish
```

---

## 🧪 Testing APIs

### Using cURL

```bash
# Get all users
curl -X GET https://localhost:7148/api/users

# Get user by ID
curl -X GET https://localhost:7148/api/users/1

# Create user
curl -X POST https://localhost:7148/api/users \
  -H "Content-Type: application/json" \
  -d '{"name":"John Doe","email":"john@example.com","phone":"+1234567890"}'

# Update user
curl -X PUT https://localhost:7148/api/users/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"name":"John Updated","email":"john@example.com","phone":"+1234567890"}'

# Delete user
curl -X DELETE https://localhost:7148/api/users/1
```

### Using PowerShell

```powershell
# Get all users
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Get

# Create user
$body = @{name="Jane Doe"; email="jane@example.com"; phone="+1987654321"} | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Post -Headers @{"Content-Type"="application/json"} -Body $body

# Update user
$body = @{id=1; name="Jane Updated"; email="jane@example.com"; phone="+1987654321"} | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:7148/api/users/1" -Method Put -Headers @{"Content-Type"="application/json"} -Body $body

# Delete user
Invoke-RestMethod -Uri "https://localhost:7148/api/users/1" -Method Delete
```

---

## 🐳 Docker Commands

### Build & Run

```bash
# Build Docker image
docker build -t userapi:latest .

# Run container
docker run -d -p 8080:8080 --name userapi-container userapi:latest

# View logs
docker logs userapi-container

# Follow logs
docker logs -f userapi-container

# Stop container
docker stop userapi-container

# Remove container
docker rm userapi-container

# Remove image
docker rmi userapi:latest
```

### Docker Compose

```bash
# Start services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Rebuild and start
docker-compose up -d --build

# Remove volumes
docker-compose down -v
```

---

## ☁️ Azure Deployment

### Azure CLI

```bash
# Login
az login

# Create resource group
az group create --name UserApiRG --location eastus

# Create App Service plan
az appservice plan create --name UserApiPlan --resource-group UserApiRG --sku B1

# Create web app
az webapp create --resource-group UserApiRG --plan UserApiPlan --name userapi-unique --runtime "DOTNET|8.0"

# Deploy ZIP
az webapp deployment source config-zip --resource-group UserApiRG --name userapi-unique --src deploy.zip

# View logs
az webapp log tail --resource-group UserApiRG --name userapi-unique

# Restart app
az webapp restart --resource-group UserApiRG --name userapi-unique
```

---

## 🐧 Linux Server Commands

### Systemd Service

```bash
# Reload systemd
sudo systemctl daemon-reload

# Enable service
sudo systemctl enable userapi.service

# Start service
sudo systemctl start userapi.service

# Stop service
sudo systemctl stop userapi.service

# Restart service
sudo systemctl restart userapi.service

# Check status
sudo systemctl status userapi.service

# View logs
sudo journalctl -u userapi.service -f
```

### Nginx

```bash
# Test configuration
sudo nginx -t

# Reload configuration
sudo systemctl reload nginx

# Restart Nginx
sudo systemctl restart nginx

# View error logs
sudo tail -f /var/log/nginx/error.log

# View access logs
sudo tail -f /var/log/nginx/access.log
```

---

## 🗑️ Database Operations

### SQLite Commands

```bash
# Open database
sqlite3 users.db

# Inside SQLite shell:

# List tables
.tables

# View table schema
.schema Users

# View all users
SELECT * FROM Users;

# View all products
SELECT * FROM Products;

# Count records
SELECT COUNT(*) FROM Users;

# Exit SQLite
.quit
```

### Database Backup & Restore

```bash
# Backup SQLite database
cp users.db users_backup_$(date +%Y%m%d).db

# PowerShell backup
Copy-Item users.db -Destination "users_backup_$(Get-Date -Format 'yyyyMMdd').db"

# Restore from backup
cp users_backup_20251026.db users.db
```

---

## 🔍 Troubleshooting Commands

### View Application Logs

```bash
# Windows Event Viewer
eventvwr

# Linux systemd logs
sudo journalctl -u userapi.service --since "1 hour ago"

# Docker logs
docker logs userapi-container --since 1h
```

### Network & Port Checking

```bash
# Check if port is in use (Windows)
netstat -ano | findstr :5000

# Check if port is in use (Linux)
sudo netstat -tulpn | grep :5000

# Kill process by port (Windows)
# Find PID first, then:
taskkill /PID <PID> /F

# Kill process by port (Linux)
sudo kill -9 $(sudo lsof -t -i:5000)
```

### Clear Caches

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Clean and rebuild
dotnet clean
dotnet build
```

---

## 📝 Code Formatting

```bash
# Format code
dotnet format

# Verify formatting
dotnet format --verify-no-changes

# Format specific project
dotnet format UserApi.csproj
```

---

## 🔀 Git Commands

### Initialize Repository

```bash
# Initialize Git repository
git init

# Add all files
git add .

# Commit
git commit -m "Initial commit"

# Add remote repository
git remote add origin <repository-url>

# Push to remote
git push -u origin main
```

### Daily Git Workflow

```bash
# Check status
git status

# Add specific file
git add <filename>

# Add all changes
git add .

# Commit changes
git commit -m "Your commit message"

# Pull latest changes
git pull

# Push changes
git push

# View log
git log --oneline
```

### Branching

```bash
# Create new branch
git checkout -b feature/new-feature

# Switch to branch
git checkout main

# List branches
git branch

# Delete branch
git branch -d feature/old-feature

# Merge branch
git checkout main
git merge feature/new-feature
```

### Stashing

```bash
# Stash changes
git stash

# List stashes
git stash list

# Apply stash
git stash pop

# Clear all stashes
git stash clear
```

### Undo Changes

```bash
# Discard changes in working directory
git checkout -- <filename>

# Unstage file
git reset HEAD <filename>

# Undo last commit (keep changes)
git reset --soft HEAD~1

# View changes
git diff
```

---

## 🔧 Development Workflow

### Starting Development

```bash
dotnet restore
dotnet build
dotnet ef database update
dotnet watch run
```

### Adding New Model

```bash
# 1. Create model class in Models/
# 2. Add DbSet to AppDbContext.cs
# 3. Create and apply migration
dotnet ef migrations add Add<ModelName>Table
dotnet ef database update
# 4. Create controller
# 5. Test with Swagger
```

### Making Model Changes

```bash
# 1. Modify model class
# 2. Create migration
dotnet ef migrations add Update<ModelName>Table
# 3. Review generated migration
# 4. Apply migration
dotnet ef database update
```

### Complete Database Reset

```bash
dotnet ef database drop --force
dotnet ef migrations remove --force
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📚 Information Commands

```bash
# .NET version
dotnet --version

# List SDKs
dotnet --list-sdks

# List runtimes
dotnet --list-runtimes

# Project info
dotnet --info

# EF Core version
dotnet ef --version

# List NuGet sources
dotnet nuget list source
```

---

## 🎯 Common Scenarios

### Scenario 1: Fresh Start (Clone Existing)

```bash
git clone <repository>
cd UserApiCRUD
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

### Scenario 1b: Fresh Start (New Project)

```bash
cd UserApiCRUD
git init
git add .
git commit -m "Initial commit"
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

### Scenario 2: Pull Latest Changes

```bash
git pull
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

### Scenario 3: Deploy to Production

```bash
dotnet build --configuration Release
dotnet ef migrations script --idempotent --output deploy.sql
dotnet publish --configuration Release --output ./publish
# Copy publish folder to server
```

### Scenario 4: Fix Migration Issues

```bash
# Remove last migration
dotnet ef migrations remove

# Or rollback and remove
dotnet ef database update <PreviousMigration>
dotnet ef migrations remove

# Recreate
dotnet ef migrations add <FixedMigrationName>
dotnet ef database update
```

---

## 🔗 Quick Links

- **Swagger UI:** https://localhost:7148/swagger
- **API Base URL:** https://localhost:7148/api
- **Users Endpoint:** https://localhost:7148/api/users
- **Products Endpoint:** https://localhost:7148/api/products

---

## 💡 Pro Tips

```bash
# Run in specific port
dotnet run --urls "https://localhost:5001;http://localhost:5000"

# Set environment variable
$env:ASPNETCORE_ENVIRONMENT="Production"

# Watch with specific files
dotnet watch --project UserApi.csproj run

# Build without restore
dotnet build --no-restore

# Publish with trimming (smaller size)
dotnet publish -c Release -r win-x64 --self-contained -p:PublishTrimmed=true
```

---

**Print this for quick reference! 📄**

