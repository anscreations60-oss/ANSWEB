-- ============================================================================
-- Theatre Advertising Booking & Enquiry Management Database Schema
-- Target: Microsoft SQL Server 2017+ / SQL Server Express / IIS Deployment
-- ============================================================================

IF DB_ID(N'TheatreAdsDb') IS NULL
BEGIN
    CREATE DATABASE [TheatreAdsDb];
END
GO

USE [TheatreAdsDb];
GO

-- 1. AdminUsers
IF OBJECT_ID(N'dbo.AdminUsers', N'U') IS NULL
CREATE TABLE dbo.AdminUsers (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AdminUsers PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL CONSTRAINT DF_AdminUsers_Role DEFAULT N'Admin',
    IsActive BIT NOT NULL CONSTRAINT DF_AdminUsers_IsActive DEFAULT 1,
    LastLoginAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AdminUsers_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_AdminUsers_Username UNIQUE (Username),
    CONSTRAINT UQ_AdminUsers_Email UNIQUE (Email)
);
GO

-- 2. StaffUsers
IF OBJECT_ID(N'dbo.StaffUsers', N'U') IS NULL
CREATE TABLE dbo.StaffUsers (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StaffUsers PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    MobileNumber NVARCHAR(25) NULL,
    Designation NVARCHAR(100) NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL CONSTRAINT DF_StaffUsers_Role DEFAULT N'Staff',
    IsActive BIT NOT NULL CONSTRAINT DF_StaffUsers_IsActive DEFAULT 1,
    LastLoginAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_StaffUsers_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_StaffUsers_Email UNIQUE (Email)
);
GO

-- 3. States
IF OBJECT_ID(N'dbo.States', N'U') IS NULL
CREATE TABLE dbo.States (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_States PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Code NVARCHAR(10) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_States_IsActive DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_States_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_States_Name UNIQUE (Name)
);
GO

-- 4. Cities
IF OBJECT_ID(N'dbo.Cities', N'U') IS NULL
CREATE TABLE dbo.Cities (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cities PRIMARY KEY,
    StateId INT NOT NULL,
    Name NVARCHAR(120) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Cities_IsActive DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Cities_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Cities_States FOREIGN KEY (StateId) REFERENCES dbo.States(Id),
    CONSTRAINT UQ_Cities_State_Name UNIQUE (StateId, Name)
);
GO

-- 5. Theatres
IF OBJECT_ID(N'dbo.Theatres', N'U') IS NULL
CREATE TABLE dbo.Theatres (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Theatres PRIMARY KEY,
    TheatreCode NVARCHAR(30) NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    CinemaChain NVARCHAR(150) NULL,
    StateId INT NOT NULL,
    CityId INT NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    PinCode NVARCHAR(15) NOT NULL,
    NumberOfScreens INT NOT NULL CONSTRAINT DF_Theatres_Screens DEFAULT 1,
    ContactPerson NVARCHAR(150) NULL,
    ContactNumber NVARCHAR(25) NULL,
    Email NVARCHAR(200) NULL,
    ImageUrl NVARCHAR(500) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Theatres_IsActive DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Theatres_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT UQ_Theatres_TheatreCode UNIQUE (TheatreCode),
    CONSTRAINT FK_Theatres_States FOREIGN KEY (StateId) REFERENCES dbo.States(Id),
    CONSTRAINT FK_Theatres_Cities FOREIGN KEY (CityId) REFERENCES dbo.Cities(Id)
);
CREATE INDEX IX_Theatres_Location_Status ON dbo.Theatres(StateId, CityId, IsActive);
CREATE INDEX IX_Theatres_Name ON dbo.Theatres(Name);
GO

-- 6. TheatreScreens
IF OBJECT_ID(N'dbo.TheatreScreens', N'U') IS NULL
CREATE TABLE dbo.TheatreScreens (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TheatreScreens PRIMARY KEY,
    TheatreId INT NOT NULL,
    ScreenName NVARCHAR(100) NOT NULL,
    SeatingCapacity INT NOT NULL,
    ScreenType NVARCHAR(50) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_TheatreScreens_IsActive DEFAULT 1,
    CONSTRAINT FK_TheatreScreens_Theatres FOREIGN KEY (TheatreId) REFERENCES dbo.Theatres(Id) ON DELETE CASCADE
);
GO

-- 7. AdvertisingFormats
IF OBJECT_ID(N'dbo.AdvertisingFormats', N'U') IS NULL
CREATE TABLE dbo.AdvertisingFormats (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AdvertisingFormats PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(600) NULL,
    IconName NVARCHAR(80) NULL,
    SampleImageUrl NVARCHAR(500) NULL,
    DisplayOrder INT NOT NULL CONSTRAINT DF_AdvertisingFormats_Order DEFAULT 0,
    IsActive BIT NOT NULL CONSTRAINT DF_AdvertisingFormats_IsActive DEFAULT 1,
    CONSTRAINT UQ_AdvertisingFormats_Name UNIQUE (Name)
);
GO

-- 8. TheatreAdvertisingFormats
IF OBJECT_ID(N'dbo.TheatreAdvertisingFormats', N'U') IS NULL
CREATE TABLE dbo.TheatreAdvertisingFormats (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TheatreAdvertisingFormats PRIMARY KEY,
    TheatreId INT NOT NULL,
    AdvertisingFormatId INT NOT NULL,
    CONSTRAINT FK_TAF_Theatres FOREIGN KEY (TheatreId) REFERENCES dbo.Theatres(Id) ON DELETE CASCADE,
    CONSTRAINT FK_TAF_Formats FOREIGN KEY (AdvertisingFormatId) REFERENCES dbo.AdvertisingFormats(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_TAF_Theatre_Format UNIQUE (TheatreId, AdvertisingFormatId)
);
GO

-- 9. Customers
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    CustomerName NVARCHAR(200) NOT NULL,
    MobileNumber NVARCHAR(25) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    CompanyName NVARCHAR(200) NULL,
    InvoiceAddress NVARCHAR(500) NULL,
    GstNumber NVARCHAR(30) NULL,
    GstCompanyName NVARCHAR(200) NULL,
    PasswordHash NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
CREATE INDEX IX_Customers_Email ON dbo.Customers(Email);
CREATE INDEX IX_Customers_Mobile ON dbo.Customers(MobileNumber);
GO

-- 10. Enquiries
IF OBJECT_ID(N'dbo.Enquiries', N'U') IS NULL
CREATE TABLE dbo.Enquiries (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Enquiries PRIMARY KEY,
    EnquiryCode NVARCHAR(30) NOT NULL,
    CustomerId INT NOT NULL,
    StateId INT NOT NULL,
    CityId INT NOT NULL,
    AdvertisingFormatId INT NOT NULL,
    CampaignFromDate DATE NOT NULL,
    CampaignToDate DATE NOT NULL,
    DurationDays INT NOT NULL,
    AdDurationSeconds INT NULL,
    Message NVARCHAR(2000) NULL,
    Status NVARCHAR(40) NOT NULL CONSTRAINT DF_Enquiries_Status DEFAULT N'New',
    AssignedStaffId INT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Enquiries_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT UQ_Enquiries_Code UNIQUE (EnquiryCode),
    CONSTRAINT FK_Enquiries_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
    CONSTRAINT FK_Enquiries_States FOREIGN KEY (StateId) REFERENCES dbo.States(Id),
    CONSTRAINT FK_Enquiries_Cities FOREIGN KEY (CityId) REFERENCES dbo.Cities(Id),
    CONSTRAINT FK_Enquiries_Formats FOREIGN KEY (AdvertisingFormatId) REFERENCES dbo.AdvertisingFormats(Id),
    CONSTRAINT FK_Enquiries_Staff FOREIGN KEY (AssignedStaffId) REFERENCES dbo.StaffUsers(Id) ON DELETE SET NULL
);
CREATE INDEX IX_Enquiries_Status_CreatedAt ON dbo.Enquiries(Status, CreatedAt DESC);
CREATE INDEX IX_Enquiries_State_City ON dbo.Enquiries(StateId, CityId);
GO

-- 11. EnquiryTheatres
IF OBJECT_ID(N'dbo.EnquiryTheatres', N'U') IS NULL
CREATE TABLE dbo.EnquiryTheatres (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EnquiryTheatres PRIMARY KEY,
    EnquiryId INT NOT NULL,
    TheatreId INT NOT NULL,
    CONSTRAINT FK_EnquiryTheatres_Enquiries FOREIGN KEY (EnquiryId) REFERENCES dbo.Enquiries(Id) ON DELETE CASCADE,
    CONSTRAINT FK_EnquiryTheatres_Theatres FOREIGN KEY (TheatreId) REFERENCES dbo.Theatres(Id),
    CONSTRAINT UQ_EnquiryTheatres UNIQUE (EnquiryId, TheatreId)
);
GO

-- 12. EnquiryRemarks
IF OBJECT_ID(N'dbo.EnquiryRemarks', N'U') IS NULL
CREATE TABLE dbo.EnquiryRemarks (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EnquiryRemarks PRIMARY KEY,
    EnquiryId INT NOT NULL,
    RemarkText NVARCHAR(2000) NOT NULL,
    CreatedByName NVARCHAR(150) NOT NULL,
    CreatedByRole NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_EnquiryRemarks_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_EnquiryRemarks_Enquiries FOREIGN KEY (EnquiryId) REFERENCES dbo.Enquiries(Id) ON DELETE CASCADE
);
GO

-- 13. Quotations
IF OBJECT_ID(N'dbo.Quotations', N'U') IS NULL
CREATE TABLE dbo.Quotations (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Quotations PRIMARY KEY,
    EnquiryId INT NOT NULL,
    QuotationNumber NVARCHAR(40) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL CONSTRAINT DF_Quotations_Currency DEFAULT N'INR',
    PdfFilePath NVARCHAR(500) NULL,
    Notes NVARCHAR(1500) NULL,
    IsSentToCustomer BIT NOT NULL CONSTRAINT DF_Quotations_Sent DEFAULT 0,
    SentAt DATETIME2 NULL,
    CreatedByName NVARCHAR(150) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Quotations_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Quotations_Number UNIQUE (QuotationNumber),
    CONSTRAINT FK_Quotations_Enquiries FOREIGN KEY (EnquiryId) REFERENCES dbo.Enquiries(Id) ON DELETE CASCADE
);
GO

-- 14. EmailSettings
IF OBJECT_ID(N'dbo.EmailSettings', N'U') IS NULL
CREATE TABLE dbo.EmailSettings (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EmailSettings PRIMARY KEY,
    SmtpHost NVARCHAR(200) NOT NULL,
    SmtpPort INT NOT NULL CONSTRAINT DF_EmailSettings_Port DEFAULT 587,
    EnableSsl BIT NOT NULL CONSTRAINT DF_EmailSettings_Ssl DEFAULT 1,
    SenderName NVARCHAR(150) NOT NULL,
    SenderEmail NVARCHAR(200) NOT NULL,
    Username NVARCHAR(200) NOT NULL,
    EncryptedPassword NVARCHAR(1000) NOT NULL,
    AdminNotificationEmail NVARCHAR(200) NOT NULL,
    SendCustomerAcknowledgement BIT NOT NULL CONSTRAINT DF_EmailSettings_Ack DEFAULT 1,
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_EmailSettings_UpdatedAt DEFAULT SYSUTCDATETIME()
);
GO

-- 15. AdminActivityLogs
IF OBJECT_ID(N'dbo.AdminActivityLogs', N'U') IS NULL
CREATE TABLE dbo.AdminActivityLogs (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AdminActivityLogs PRIMARY KEY,
    ActorName NVARCHAR(150) NOT NULL,
    ActorRole NVARCHAR(50) NOT NULL,
    Action NVARCHAR(100) NOT NULL,
    EntityType NVARCHAR(100) NOT NULL,
    EntityId NVARCHAR(50) NULL,
    Details NVARCHAR(1000) NULL,
    IpAddress NVARCHAR(64) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AdminActivityLogs_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_AdminActivityLogs_CreatedAt ON dbo.AdminActivityLogs(CreatedAt DESC);
GO

-- 16. SiteSettings
IF OBJECT_ID(N'dbo.SiteSettings', N'U') IS NULL
CREATE TABLE dbo.SiteSettings (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteSettings PRIMARY KEY,
    CompanyName NVARCHAR(150) NOT NULL,
    OfficeTitle NVARCHAR(150) NOT NULL,
    AddressLine NVARCHAR(500) NOT NULL,
    ShortAddress NVARCHAR(250) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    AlternatePhone NVARCHAR(50) NULL,
    ContactEmail NVARCHAR(200) NOT NULL,
    ContactPointName NVARCHAR(150) NULL,
    BusinessHours NVARCHAR(150) NULL,
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_SiteSettings_UpdatedAt DEFAULT SYSUTCDATETIME()
);
GO

-- 17. MoviePosters
IF OBJECT_ID(N'dbo.MoviePosters', N'U') IS NULL
CREATE TABLE dbo.MoviePosters (
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MoviePosters PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    ReleaseDate DATETIME2 NOT NULL,
    Language NVARCHAR(80) NULL,
    Genre NVARCHAR(100) NULL,
    Description NVARCHAR(600) NULL,
    PosterUrl NVARCHAR(500) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_MoviePosters_IsActive DEFAULT 1,
    DisplayOrder INT NOT NULL CONSTRAINT DF_MoviePosters_DisplayOrder DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_MoviePosters_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_MoviePosters_IsActive_ReleaseDate ON dbo.MoviePosters(IsActive, ReleaseDate);
GO
