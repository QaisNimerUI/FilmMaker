/*
Part 3: Users and Role Profiles.
*/


USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Users
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    Email NVARCHAR(320) NOT NULL,
    Password NVARCHAR(500) NOT NULL,
    PhoneNumber NVARCHAR(30) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    IsVerified BIT NOT NULL DEFAULT 0,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

CREATE TABLE FilmMaker.AdminProfiles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_AdminProfiles PRIMARY KEY (Id),

    CONSTRAINT FK_AdminProfiles_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT UQ_AdminProfiles_UserId UNIQUE (UserId)
);
GO

CREATE TABLE FilmMaker.LocationManagerProfiles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    IBAN NVARCHAR(100) NULL,
    YearsOfExperience INT NULL,
    CommissionPercentage DECIMAL(5,2) NULL,
    Bio NVARCHAR(MAX) NULL,
    Rating DECIMAL(3,2) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationManagerProfiles PRIMARY KEY (Id),

    CONSTRAINT FK_LocationManagerProfiles_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT UQ_LocationManagerProfiles_UserId UNIQUE (UserId)
);
GO

CREATE TABLE FilmMaker.LocationOwnerProfiles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    IBAN NVARCHAR(100) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationOwnerProfiles PRIMARY KEY (Id),

    CONSTRAINT FK_LocationOwnerProfiles_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT UQ_LocationOwnerProfiles_UserId UNIQUE (UserId)
);
GO

CREATE TABLE FilmMaker.ProductionCompanyProfiles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    ProductionCompanyName NVARCHAR(200) NOT NULL,
    CountryId BIGINT NOT NULL,
    CityId BIGINT NOT NULL,
    ProductionTypeId BIGINT NULL,
    ProductionCompanyDescription NVARCHAR(MAX) NULL,
    Website NVARCHAR(500) NULL,
    Logo NVARCHAR(500) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ProductionCompanyProfiles PRIMARY KEY (Id),

    CONSTRAINT FK_ProductionCompanyProfiles_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_ProductionCompanyProfiles_Countries
        FOREIGN KEY (CountryId)
        REFERENCES FilmMaker.Countries(Id),

    CONSTRAINT FK_ProductionCompanyProfiles_Cities
        FOREIGN KEY (CityId)
        REFERENCES FilmMaker.Cities(Id),

    CONSTRAINT FK_ProductionCompanyProfiles_ProjectTypes
        FOREIGN KEY (ProductionTypeId)
        REFERENCES FilmMaker.ProjectTypes(Id),

    CONSTRAINT UQ_ProductionCompanyProfiles_UserId UNIQUE (UserId)
);
GO

CREATE TABLE FilmMaker.ServiceProviderProfiles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    IBAN NVARCHAR(100) NULL,
    ServiceTypeId BIGINT NOT NULL,
    Description NVARCHAR(MAX) NULL,
    StartingPrice DECIMAL(18,2) NULL,
    ProfileImage NVARCHAR(500) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceProviderProfiles PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceProviderProfiles_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_ServiceProviderProfiles_ServiceTypes
        FOREIGN KEY (ServiceTypeId)
        REFERENCES FilmMaker.ServiceTypes(Id),

    CONSTRAINT UQ_ServiceProviderProfiles_UserId UNIQUE (UserId)
);
GO