# Entity Framework Core Migration Quick Reference Guide

## 🔧 Installation & Setup

### Install EF Core Tools (One-time setup)
```bash
dotnet tool install --global dotnet-ef
```

### Update EF Core Tools
```bash
dotnet tool update --global dotnet-ef
```

### Verify Installation
```bash
dotnet ef --version
```

Expected output: `Entity Framework Core .NET Command-line Tools 9.x.x`

---

## 📝 Creating Migrations

### Basic Migration Creation
```bash
dotnet ef migrations add <MigrationName>
```

### Examples
```bash
# Initial database setup
dotnet ef migrations add InitialCreate

# Adding a new table
dotnet ef migrations add AddProductTable

# Adding a column
dotnet ef migrations add AddUserPhoneNumber

# Creating an index
dotnet ef migrations add AddEmailIndex

# Modifying table
dotnet ef migrations add UpdateUserTable
```

### Advanced Migration Options
```bash
# Specify output directory
dotnet ef migrations add AddUserTable --output-dir Data/Migrations

# Specify startup project
dotnet ef migrations add AddUserTable --startup-project ../WebApp

# Specify DbContext (if multiple exist)
dotnet ef migrations add AddUserTable --context AppDbContext

# Use specific namespace
dotnet ef migrations add AddUserTable --namespace UserApi.Data.Migrations
```

---

## 🔄 Applying Migrations

### Apply All Pending Migrations
```bash
dotnet ef database update
```

### Apply to Specific Migration
```bash
dotnet ef database update <MigrationName>
```

### Examples
```bash
# Update to specific migration
dotnet ef database update AddProductTable

# Revert to initial migration
dotnet ef database update InitialCreate

# Revert all migrations (clean slate)
dotnet ef database update 0
```

### Apply with Options
```bash
# Verbose output
dotnet ef database update --verbose

# Apply to specific connection string
dotnet ef database update --connection "Data Source=production.db"
```

---

## 📋 Viewing Migration Information

### List All Migrations
```bash
dotnet ef migrations list
```

Output shows:
- Applied migrations (in database)
- Pending migrations (not yet applied)

### View Migration as SQL Script
```bash
# Generate SQL for all migrations
dotnet ef migrations script

# Generate SQL from specific migration to another
dotnet ef migrations script <FromMigration> <ToMigration>

# Save to file
dotnet ef migrations script --output migration.sql

# Generate idempotent script (safe to run multiple times)
dotnet ef migrations script --idempotent
```

### Examples
```bash
# Script from InitialCreate to AddProductTable
dotnet ef migrations script InitialCreate AddProductTable

# Script all migrations to file
dotnet ef migrations script --output Scripts/deploy.sql

# Create production-ready script
dotnet ef migrations script --idempotent --output production-migration.sql
```

---

## ❌ Removing Migrations

### Remove Last Migration (Not Applied Yet)
```bash
dotnet ef migrations remove
```

### Force Remove (Use with Caution!)
```bash
dotnet ef migrations remove --force
```

**⚠️ Important:**
- Only remove migrations that haven't been applied to production
- If migration is already applied, first rollback: `dotnet ef database update <PreviousMigration>`
- Then remove: `dotnet ef migrations remove`

### Example Workflow for Removing Applied Migration
```bash
# 1. Rollback the migration
dotnet ef database update <PreviousMigrationName>

# 2. Remove the migration
dotnet ef migrations remove

# 3. Make your changes to the model

# 4. Create new migration
dotnet ef migrations add <NewMigrationName>

# 5. Apply new migration
dotnet ef database update
```

---

## 🗄️ Database Management

### View Database Information
```bash
dotnet ef dbcontext info
```

Shows:
- Provider name (e.g., SQLite, SQL Server)
- Database name
- Connection string (masked)

### List All DbContexts
```bash
dotnet ef dbcontext list
```

### Drop Database
```bash
# With confirmation prompt
dotnet ef database drop

# Without confirmation (use in scripts)
dotnet ef database drop --force

# Dry run (show what would be deleted)
dotnet ef database drop --dry-run
```

### Complete Database Reset
```bash
# Step 1: Drop existing database
dotnet ef database drop --force

# Step 2: Recreate with migrations
dotnet ef database update
```

---

## 🔨 Scaffolding (Reverse Engineering)

### Generate Models from Existing Database
```bash
dotnet ef dbcontext scaffold "<ConnectionString>" <Provider> --output-dir Models
```

### Examples
```bash
# Scaffold from SQLite
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models

# Scaffold with DbContext in separate folder
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --context-dir Data

# Scaffold specific tables
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --table Users --table Products

# Force overwrite existing files
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --force

# Use Data Annotations instead of Fluent API
dotnet ef dbcontext scaffold "Data Source=users.db" Microsoft.EntityFrameworkCore.Sqlite --output-dir Models --data-annotations
```

---

## 🎯 Common Workflows

### Workflow 1: Creating Your First Migration

```bash
# 1. Create your model classes (e.g., User.cs, Product.cs)
# 2. Add DbSet properties to your DbContext
# 3. Create initial migration
dotnet ef migrations add InitialCreate

# 4. Review generated migration files in Migrations folder
# 5. Apply migration to create database
dotnet ef database update

# 6. Verify database created
dotnet ef dbcontext info
```

### Workflow 2: Adding a New Model to Existing Database

```bash
# 1. Create new model class (e.g., Product.cs)
# 2. Add DbSet<Product> to DbContext
# 3. Create migration
dotnet ef migrations add AddProductTable

# 4. Review generated migration
dotnet ef migrations list

# 5. Apply migration
dotnet ef database update

# 6. Verify changes
dotnet ef migrations list
```

### Workflow 3: Modifying an Existing Model

```bash
# 1. Modify your model (e.g., add new property to User.cs)
# 2. Create migration
dotnet ef migrations add AddPhoneToUser

# 3. Review generated migration file
# 4. Apply migration
dotnet ef database update
```

### Workflow 4: Fixing a Mistake in Migration

**If migration NOT yet applied:**
```bash
# 1. Remove the migration
dotnet ef migrations remove

# 2. Fix your model
# 3. Create new migration
dotnet ef migrations add <FixedMigrationName>
```

**If migration ALREADY applied:**
```bash
# 1. Rollback to previous migration
dotnet ef database update <PreviousMigrationName>

# 2. Remove the bad migration
dotnet ef migrations remove

# 3. Fix your model
# 4. Create corrected migration
dotnet ef migrations add <CorrectedMigrationName>

# 5. Apply new migration
dotnet ef database update
```

### Workflow 5: Preparing for Production Deployment

```bash
# 1. Ensure all migrations are created and tested locally
dotnet ef migrations list

# 2. Generate production SQL script
dotnet ef migrations script --idempotent --output deployment.sql

# 3. Review the SQL script
# 4. Test script on staging environment
# 5. Apply to production using the SQL script (not dotnet ef database update)
```

---

## 🚨 Troubleshooting

### Error: "Could not execute because the specified command or file was not found"
**Solution:**
```bash
dotnet tool install --global dotnet-ef
```

### Error: "Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design"
**Solution:**
```bash
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### Error: "No DbContext was found"
**Solution:**
```bash
# Specify the DbContext explicitly
dotnet ef migrations add <Name> --context AppDbContext
```

### Error: "Build failed"
**Solution:**
```bash
# Fix compilation errors first
dotnet build

# Then retry migration command
```

### Error: "The migration has already been applied to the database"
**Solution:**
```bash
# To remove applied migration, first rollback
dotnet ef database update <PreviousMigrationName>

# Then remove migration
dotnet ef migrations remove
```

### Database Locked (SQLite)
**Solution:**
```bash
# Stop all running instances of your application
# Close any database browsers
# Delete .db-shm and .db-wal files
# Retry the command
```

---

## 🔍 Best Practices

### 1. Migration Naming Convention
```bash
# ✅ Good - Descriptive names
dotnet ef migrations add CreateUserTable
dotnet ef migrations add AddEmailToUser
dotnet ef migrations add AddUserProductRelationship
dotnet ef migrations add CreateIndexOnUserEmail

# ❌ Bad - Generic names
dotnet ef migrations add Update
dotnet ef migrations add Changes
dotnet ef migrations add Fix
```

### 2. Review Before Applying
```bash
# Always review generated migration code before applying
dotnet ef migrations add AddNewFeature
# Review the generated files in Migrations folder
dotnet ef database update
```

### 3. Keep Migrations Small
- Create focused migrations for specific changes
- Don't combine unrelated changes in one migration
- Easier to rollback if needed

### 4. Never Modify Applied Migrations
- Once a migration is applied (especially in production), don't modify it
- Create a new migration to make corrections

### 5. Version Control
- Commit migration files to source control
- Migrations should be part of your codebase

### 6. Production Safety
```bash
# Generate SQL scripts for production
dotnet ef migrations script --idempotent --output deploy.sql

# Review script before running on production
# Apply manually or through deployment pipeline
```

---

## 📊 Quick Command Reference Table

| Task | Command |
|------|---------|
| Install EF Tools | `dotnet tool install --global dotnet-ef` |
| Update EF Tools | `dotnet tool update --global dotnet-ef` |
| Create Migration | `dotnet ef migrations add <Name>` |
| Apply Migrations | `dotnet ef database update` |
| List Migrations | `dotnet ef migrations list` |
| Remove Last Migration | `dotnet ef migrations remove` |
| Rollback Migration | `dotnet ef database update <PreviousMigration>` |
| Generate SQL Script | `dotnet ef migrations script` |
| Drop Database | `dotnet ef database drop` |
| DbContext Info | `dotnet ef dbcontext info` |
| Scaffold from DB | `dotnet ef dbcontext scaffold` |

---

## 🎓 Learning Resources

- [EF Core Migrations Overview](https://docs.microsoft.com/ef/core/managing-schemas/migrations/)
- [EF Core CLI Reference](https://docs.microsoft.com/ef/core/cli/dotnet)
- [Migration Customization](https://docs.microsoft.com/ef/core/managing-schemas/migrations/operations)

---

**💡 Pro Tip:** Keep this guide bookmarked for quick reference during development!

