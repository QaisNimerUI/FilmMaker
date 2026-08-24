USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.LocationManagerCities
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationManagerId BIGINT NOT NULL,
    CityId BIGINT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationManagerCities PRIMARY KEY (Id),

    CONSTRAINT FK_LocationManagerCities_LocationManagerProfiles
        FOREIGN KEY (LocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id),

    CONSTRAINT FK_LocationManagerCities_Cities
        FOREIGN KEY (CityId)
        REFERENCES FilmMaker.Cities(Id),

    CONSTRAINT UQ_LocationManagerCities
        UNIQUE (LocationManagerId, CityId)
);
GO

CREATE TABLE FilmMaker.ServiceProviderCities
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ServiceProviderId BIGINT NOT NULL,
    CityId BIGINT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceProviderCities PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceProviderCities_ServiceProviderProfiles
        FOREIGN KEY (ServiceProviderId)
        REFERENCES FilmMaker.ServiceProviderProfiles(Id),

    CONSTRAINT FK_ServiceProviderCities_Cities
        FOREIGN KEY (CityId)
        REFERENCES FilmMaker.Cities(Id),

    CONSTRAINT UQ_ServiceProviderCities
        UNIQUE (ServiceProviderId, CityId)
);
GO

CREATE TABLE FilmMaker.LocationManagerProjects
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationManagerId BIGINT NOT NULL,
    ProjectName NVARCHAR(200) NOT NULL,
    ProjectType NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    StartDate DATE NULL,
    EndDate DATE NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationManagerProjects PRIMARY KEY (Id),

    CONSTRAINT FK_LocationManagerProjects_LocationManagerProfiles
        FOREIGN KEY (LocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id)
);
GO