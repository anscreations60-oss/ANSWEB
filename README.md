# Theatre Advertising Booking & Enquiry Management Portal

A production-ready full-stack web application for exploring cinema theatres across India by State and City, submitting advertising rate enquiries, and managing theatres, locations, enquiries, quotations, reports, and SMTP notifications from a role-based Admin Panel.

## Technology Stack

- **Frontend:** React 18, Vite, Bootstrap 5, Bootstrap Icons, React Router v6, Axios
- **Backend:** ASP.NET Core Web API (.NET 8 LTS), Entity Framework Core 8, JWT Bearer Auth, BCrypt, ClosedXML (Excel), QuestPDF (PDF), MailKit (SMTP)
- **Database:** Microsoft SQL Server (SQL Server 2017+ / Express / LocalDB)
- **Hosting:** Windows Server + IIS (`AspNetCoreModuleV2` InProcess)

## Project Structure

```text
ANSWEB/
├── backend/
│   ├── TheatreAds.sln
│   └── TheatreAds.Api/
│       ├── Controllers/       # Public, Auth, AdminLocations, AdminTheatres, AdminEnquiries, AdminReports, AdminSettings
│       ├── Data/              # AppDbContext, DbInitializer
│       ├── DTOs/              # Request/Response models
│       ├── Entities/          # EF Core SQL Server entities (15 tables)
│       ├── Middleware/        # GlobalExceptionMiddleware
│       ├── Migrations/        # EF Core InitialCreate migration
│       ├── Services/          # JwtTokenService, EmailService, ExcelService, PdfReportService, ReportService, ActivityLogService
│       ├── Program.cs
│       ├── appsettings.json
│       └── web.config         # Windows IIS hosting config
├── frontend/
│   ├── src/
│   │   ├── api/               # Axios client with JWT interceptor
│   │   ├── components/        # AskForRateModal, SeoHead
│   │   ├── context/           # AuthContext
│   │   ├── layouts/           # PublicLayout, AdminLayout
│   │   └── pages/
│   │       ├── public/        # Home, About, ExploreTheatres, Formats, Contact
│   │       └── admin/         # Login, Dashboard, Theatres, Locations, Formats, Enquiries, Reports, Users, Settings, Logs
│   └── package.json
├── database/
│   ├── 01_CreateSchema.sql    # Full T-SQL DDL for all 15 tables, FKs, and indexes
│   ├── 02_SeedData.sql        # Advertising formats seed SQL
│   └── 03_BackupProcedure.sql # SQL Server backup stored procedure
└── docs/
    ├── DEPLOYMENT_IIS_SQLSERVER.md
    └── API_REFERENCE.md
```

## Quick Start (Local Development)

### 1. Backend API
```powershell
cd backend
dotnet restore TheatreAds.sln
dotnet run --project TheatreAds.Api --urls http://localhost:5080
```
On first run, `DbInitializer` automatically applies EF Core migrations to `(localdb)\MSSQLLocalDB` (`TheatreAdsDb`) and seeds:
- **SuperAdmin:** `admin` / `Admin@123`
- **Sample Staff:** `priya.sharma@cinereachmedia.in` / `Staff@123`
- **Sample States, Cities, Formats, and Theatres** for initial testing.

### 2. Frontend React App
```powershell
cd frontend
npm install
npm run dev
```
Open `http://localhost:5173`. API requests to `/api` and `/uploads` are proxied automatically to `http://localhost:5080`.

> **Security Note:** Change the default `admin` password and `Jwt:Key` in `appsettings.json` before deploying to production.
