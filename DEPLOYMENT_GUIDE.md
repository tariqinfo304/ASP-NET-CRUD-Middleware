# Deployment Guide - UserApi CRUD

Comprehensive guide for deploying the UserApi application to various environments.

## 📋 Table of Contents

- [Pre-Deployment Checklist](#pre-deployment-checklist)
- [Local Deployment](#local-deployment)
- [IIS Deployment (Windows)](#iis-deployment-windows)
- [Docker Deployment](#docker-deployment)
- [Azure App Service](#azure-app-service)
- [Linux Server Deployment](#linux-server-deployment)
- [Environment Configuration](#environment-configuration)
- [Database Deployment](#database-deployment)

---

## ✅ Pre-Deployment Checklist

Before deploying, ensure:

- [ ] All tests pass
- [ ] No compilation errors or warnings
- [ ] Database migrations are up to date
- [ ] Connection strings configured for production
- [ ] Sensitive data removed from appsettings.json
- [ ] CORS policies configured (if needed)
- [ ] Logging configured appropriately
- [ ] SSL certificates ready (for HTTPS)

---

## 🖥️ Local Deployment

### Development Build

```bash
# Clean previous builds
dotnet clean

# Restore packages
dotnet restore

# Build the project
dotnet build --configuration Debug

# Run the application
dotnet run
```

### Production Build

```bash
# Build in Release mode
dotnet build --configuration Release

# Run the release build
dotnet run --configuration Release
```

---

## 🌐 IIS Deployment (Windows)

### Prerequisites

1. **Install .NET 8.0 Hosting Bundle**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Install ASP.NET Core Runtime + Hosting Bundle

2. **Enable IIS**
   - Open "Turn Windows features on or off"
   - Enable "Internet Information Services"
   - Enable "World Wide Web Services" → "Application Development Features" → "ASP.NET 4.8"

### Step 1: Publish the Application

```bash
# Navigate to project directory
cd E:\.net\UserApiCRUD

# Publish to a folder
dotnet publish --configuration Release --output C:\inetpub\wwwroot\UserApi
```

### Step 2: Configure IIS

1. **Open IIS Manager** (`inetmgr`)

2. **Create Application Pool:**
   - Right-click "Application Pools" → "Add Application Pool"
   - Name: `UserApiPool`
   - .NET CLR Version: `No Managed Code`
   - Click OK

3. **Create Website:**
   - Right-click "Sites" → "Add Website"
   - Site name: `UserApi`
   - Application pool: `UserApiPool`
   - Physical path: `C:\inetpub\wwwroot\UserApi`
   - Binding: HTTP, Port 80 (or HTTPS with SSL)
   - Click OK

4. **Configure Application Pool Settings:**
   - Select `UserApiPool`
   - Advanced Settings → Process Model → Identity → `ApplicationPoolIdentity`
   - Advanced Settings → General → Start Mode → `AlwaysRunning`

### Step 3: Update Configuration

Edit `C:\inetpub\wwwroot\UserApi\appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=C:\\inetpub\\wwwroot\\UserApi\\users.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Step 4: Set Permissions

```powershell
# Grant IIS_IUSRS read access
icacls "C:\inetpub\wwwroot\UserApi" /grant "IIS_IUSRS:(OI)(CI)RX" /T

# Grant write access for database
icacls "C:\inetpub\wwwroot\UserApi\users.db" /grant "IIS_IUSRS:(OI)(CI)M"
```

### Step 5: Browse Application

Navigate to: `http://localhost/swagger`

---

## 🐳 Docker Deployment

### Create Dockerfile

Create `Dockerfile` in project root:

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ["UserApi.csproj", "./"]
RUN dotnet restore "UserApi.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "UserApi.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "UserApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserApi.dll"]
```

### Create .dockerignore

Create `.dockerignore`:

```
bin/
obj/
*.db
*.db-shm
*.db-wal
Migrations/
```

### Build and Run Docker Container

```bash
# Build the Docker image
docker build -t userapi:latest .

# Run the container
docker run -d -p 8080:8080 -p 8081:8081 --name userapi-container userapi:latest

# View logs
docker logs userapi-container

# Stop container
docker stop userapi-container

# Remove container
docker rm userapi-container
```

### Docker Compose (Optional)

Create `docker-compose.yml`:

```yaml
version: '3.8'

services:
  userapi:
    build: .
    ports:
      - "8080:8080"
      - "8081:8081"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
    volumes:
      - ./data:/app/data
    restart: unless-stopped
```

Run with Docker Compose:

```bash
# Start services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

---

## ☁️ Azure App Service

### Using Azure CLI

#### Prerequisites

```bash
# Install Azure CLI
# Download from: https://aka.ms/installazurecliwindows

# Login to Azure
az login
```

#### Deployment Steps

```bash
# Create resource group
az group create --name UserApiResourceGroup --location eastus

# Create App Service plan
az appservice plan create --name UserApiPlan --resource-group UserApiResourceGroup --sku B1 --is-linux

# Create web app
az webapp create --resource-group UserApiResourceGroup --plan UserApiPlan --name userapi-unique-name --runtime "DOTNET|8.0"

# Deploy application
dotnet publish --configuration Release

# Create ZIP file (PowerShell)
Compress-Archive -Path .\bin\Release\net8.0\publish\* -DestinationPath deploy.zip

# Deploy ZIP to Azure
az webapp deployment source config-zip --resource-group UserApiResourceGroup --name userapi-unique-name --src deploy.zip
```

### Using Visual Studio

1. Right-click project → **Publish**
2. Select **Azure** → **Next**
3. Select **Azure App Service (Windows)** → **Next**
4. Sign in to Azure account
5. Create new App Service or select existing
6. Click **Finish** → **Publish**

### Configure Azure App Service

```bash
# Set environment variables
az webapp config appsettings set --resource-group UserApiResourceGroup --name userapi-unique-name --settings ASPNETCORE_ENVIRONMENT=Production

# Enable HTTPS only
az webapp update --resource-group UserApiResourceGroup --name userapi-unique-name --https-only true

# View logs
az webapp log tail --resource-group UserApiResourceGroup --name userapi-unique-name
```

---

## 🐧 Linux Server Deployment

### Prerequisites

```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install .NET 8.0 Runtime
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0 --runtime aspnetcore

# Add to PATH
echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
source ~/.bashrc
```

### Deploy Application

```bash
# Create directory
sudo mkdir -p /var/www/userapi
sudo chown $USER:$USER /var/www/userapi

# Copy published files (from Windows to Linux)
# Use WinSCP, FileZilla, or scp command

# On Windows: Publish first
dotnet publish --configuration Release --output ./publish

# Transfer files to Linux server
scp -r ./publish/* user@server:/var/www/userapi/
```

### Create Systemd Service

Create `/etc/systemd/system/userapi.service`:

```ini
[Unit]
Description=UserApi ASP.NET Core Application
After=network.target

[Service]
WorkingDirectory=/var/www/userapi
ExecStart=/home/yourusername/.dotnet/dotnet /var/www/userapi/UserApi.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=userapi
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

### Start Service

```bash
# Reload systemd
sudo systemctl daemon-reload

# Enable service
sudo systemctl enable userapi.service

# Start service
sudo systemctl start userapi.service

# Check status
sudo systemctl status userapi.service

# View logs
sudo journalctl -u userapi.service -f
```

### Configure Nginx Reverse Proxy

Install Nginx:

```bash
sudo apt install nginx -y
```

Create `/etc/nginx/sites-available/userapi`:

```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

Enable site:

```bash
sudo ln -s /etc/nginx/sites-available/userapi /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

---

## ⚙️ Environment Configuration

### Production appsettings.json

Create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=/var/www/userapi/data/users.db"
  },
  "AllowedHosts": "yourdomain.com"
}
```

### Environment Variables

**Windows:**
```powershell
$env:ASPNETCORE_ENVIRONMENT="Production"
dotnet run
```

**Linux:**
```bash
export ASPNETCORE_ENVIRONMENT=Production
dotnet run
```

---

## 🗄️ Database Deployment

### Option 1: Use Migrations (Recommended)

```bash
# On production server
cd /var/www/userapi
dotnet ef database update --connection "Data Source=/var/www/userapi/data/users.db"
```

### Option 2: Use SQL Script

```bash
# Generate SQL script on development machine
dotnet ef migrations script --idempotent --output deployment.sql

# Copy to production server
scp deployment.sql user@server:/var/www/userapi/

# Apply manually or via script
```

### Option 3: Copy Database File

```bash
# Copy existing users.db from development to production
scp users.db user@server:/var/www/userapi/data/

# Set permissions
sudo chown www-data:www-data /var/www/userapi/data/users.db
sudo chmod 644 /var/www/userapi/data/users.db
```

---

## 🔒 Security Best Practices

### 1. Use HTTPS

```bash
# Install Certbot for Let's Encrypt SSL
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d yourdomain.com
```

### 2. Secure appsettings.json

- Never commit sensitive data to version control
- Use environment variables or Azure Key Vault
- Set proper file permissions (Linux: `chmod 600`)

### 3. Enable CORS (If Needed)

In `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder
            .WithOrigins("https://yourdomain.com")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// After app.Build()
app.UseCors("AllowSpecificOrigin");
```

### 4. Rate Limiting

Install package:
```bash
dotnet add package AspNetCoreRateLimit
```

---

## 📊 Monitoring & Logging

### Application Insights (Azure)

```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

In `Program.cs`:
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### File Logging (Serilog)

```bash
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.File
```

In `Program.cs`:
```csharp
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/userapi-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
```

---

## 🔧 Troubleshooting Deployment

### Issue: Application not starting

**Check logs:**
```bash
# IIS: Event Viewer → Windows Logs → Application
# Linux: sudo journalctl -u userapi.service -f
# Docker: docker logs userapi-container
```

### Issue: Database connection fails

**Verify:**
- Connection string is correct
- Database file exists
- Proper permissions set
- Path is absolute, not relative

### Issue: 502 Bad Gateway (Nginx)

**Check:**
```bash
# Verify app is running
sudo systemctl status userapi.service

# Check Nginx configuration
sudo nginx -t

# View Nginx error logs
sudo tail -f /var/log/nginx/error.log
```

---

## 📚 Additional Resources

- [ASP.NET Core Hosting](https://docs.microsoft.com/aspnet/core/host-and-deploy/)
- [Deploy to Azure](https://docs.microsoft.com/azure/app-service/quickstart-dotnetcore)
- [Docker Documentation](https://docs.docker.com/)
- [IIS Hosting Guide](https://docs.microsoft.com/aspnet/core/host-and-deploy/iis/)

---

**Good luck with your deployment! 🚀**

