# Windows IIS & SQL Server Deployment Guide

This guide describes how to deploy the **Theatre Advertising Booking & Enquiry Management Portal** on a Windows Server running IIS and Microsoft SQL Server.

---

## 1. Prerequisites on Windows Server

1. **Microsoft SQL Server** (2017, 2019, 2022, or SQL Server Express)
2. **.NET 8.0 Hosting Bundle** (installs the .NET 8 Runtime + ASP.NET Core Module v2 for IIS)
3. **IIS (Internet Information Services)** with `Static Content`, `Default Document`, and `ASP.NET Core Module v2` enabled
4. **Node.js 18+** (only required on the build machine to compile the React frontend)

---

## 2. Database Setup (SQL Server)

### Option A: Automatic EF Core Migration on Startup
Update `ConnectionStrings:DefaultConnection` in `appsettings.json` (or `appsettings.Production.json`):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SQL_SERVER;Database=TheatreAdsDb;User Id=theatreads_app;Password=STRONG_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```
When the API starts for the first time, `DbInitializer.SeedAsync()` creates/migrates all tables and seeds the initial admin user (`admin` / `Admin@123`) and sample data.

### Option B: Manual T-SQL Script Provisioning
Run the scripts in `database/` in order using SSMS or `sqlcmd`:
1. `database/01_CreateSchema.sql`
2. `database/02_SeedData.sql`
3. `database/03_BackupProcedure.sql`

> Ensure the IIS Application Pool identity (or SQL login) has `db_owner` (for migrations/backups) or `db_datareader` + `db_datawriter` + `BACKUP DATABASE` permissions.

---

## 3. Build Frontend & Publish Backend Together (Single-Site IIS Hosting)

Serving the React production build directly from ASP.NET Core `wwwroot` avoids cross-origin issues and allows clean SPA routing under a single IIS site.

1. Build the React frontend:
   ```powershell
   cd frontend
   npm install
   npm run build
   ```
2. Copy the compiled `frontend/dist/*` files into `backend/TheatreAds.Api/wwwroot/`:
   ```powershell
   Copy-Item -Path ".\frontend\dist\*" -Destination ".\backend\TheatreAds.Api\wwwroot\" -Recurse -Force
   ```
3. Publish the ASP.NET Core application:
   ```powershell
   cd backend
   dotnet publish TheatreAds.Api\TheatreAds.Api.csproj -c Release -o C:\inetpub\wwwroot\TheatreAds
   ```

---

## 4. IIS Site & Application Pool Configuration

1. Open **IIS Manager**.
2. Create an Application Pool named `TheatreAdsPool`:
   - **.NET CLR Version:** `No Managed Code`
   - **Managed Pipeline Mode:** `Integrated`
3. Create a new Website (or Application) pointing to `C:\inetpub\wwwroot\TheatreAds`.
4. Grant **Modify** permissions on the following folders to `IIS AppPool\TheatreAdsPool`:
   - `C:\inetpub\wwwroot\TheatreAds\wwwroot\uploads` (theatre images & quotation PDFs)
   - `C:\inetpub\wwwroot\TheatreAds\App_Data` (DataProtection keys & SQL `.bak` backups)
   - `C:\inetpub\wwwroot\TheatreAds\logs` (stdout logs if enabled)
5. Update `appsettings.json` in `C:\inetpub\wwwroot\TheatreAds`:
   - Set a strong 64+ character `Jwt:Key`.
   - Set `Cors:AllowedOrigins` to your production domain (e.g., `https://ads.yourdomain.com`).
6. Bind an HTTPS certificate (Let's Encrypt / Enterprise SSL) on port 443.

---

## 5. Post-Deployment Checklist

1. Browse to `https://your-domain/admin/login` and sign in with `admin` / `Admin@123`.
2. Immediately change the default admin password or create a dedicated `SuperAdmin` account under **Staff & Users**.
3. Open **SMTP & Backup**, configure your production SMTP server (`smtp.office365.com`, `smtp.gmail.com`, SendGrid, etc.), save, and send a **Test Email**.
4. Verify **Create SQL Backup Now** succeeds and writes a `.bak` file to `App_Data\Backups`.
5. Upload your live theatre master list via **Theatres -> Bulk Upload (Excel/CSV)**.
