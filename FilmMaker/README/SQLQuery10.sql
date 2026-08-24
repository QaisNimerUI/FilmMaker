USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Itineraries
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationManagerId BIGINT NOT NULL,
    ProjectId BIGINT NULL,

    Title NVARCHAR(200) NOT NULL,
    StartDate DATE NULL,
    EndDate DATE NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Itineraries PRIMARY KEY (Id),

    CONSTRAINT FK_Itineraries_LocationManagerProfiles
        FOREIGN KEY (LocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id),

    CONSTRAINT FK_Itineraries_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id)
);
GO

CREATE TABLE FilmMaker.ItineraryStops
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ItineraryId BIGINT NOT NULL,
    LocationId BIGINT NULL,

    ExternalLocationName NVARCHAR(200) NULL,
    Latitude DECIMAL(9,6) NULL,
    Longitude DECIMAL(9,6) NULL,

    VisitDate DATE NULL,
    ArrivalTime TIME NULL,
    DepartureTime TIME NULL,

    StopOrder INT NOT NULL,
    Notes NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ItineraryStops PRIMARY KEY (Id),

    CONSTRAINT FK_ItineraryStops_Itineraries
        FOREIGN KEY (ItineraryId)
        REFERENCES FilmMaker.Itineraries(Id),

    CONSTRAINT FK_ItineraryStops_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id)
);
GO

CREATE TABLE FilmMaker.ItineraryCrewMembers
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ItineraryId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    JobTitleId BIGINT NOT NULL,
    PhoneNumber NVARCHAR(30) NULL,
    Notes NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ItineraryCrewMembers PRIMARY KEY (Id),

    CONSTRAINT FK_ItineraryCrewMembers_Itineraries
        FOREIGN KEY (ItineraryId)
        REFERENCES FilmMaker.Itineraries(Id),

    CONSTRAINT FK_ItineraryCrewMembers_JobTitles
        FOREIGN KEY (JobTitleId)
        REFERENCES FilmMaker.JobTitles(Id)
);
GO

CREATE TABLE FilmMaker.ItineraryDrivers
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ItineraryId BIGINT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    PhoneNumber NVARCHAR(30) NULL,
    LicenseNumber NVARCHAR(100) NULL,
    Notes NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ItineraryDrivers PRIMARY KEY (Id),

    CONSTRAINT FK_ItineraryDrivers_Itineraries
        FOREIGN KEY (ItineraryId)
        REFERENCES FilmMaker.Itineraries(Id)
);
GO

CREATE TABLE FilmMaker.ItineraryVehicles
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ItineraryId BIGINT NOT NULL,
    DriverId BIGINT NULL,

    VehicleType NVARCHAR(100) NOT NULL,
    PlateNumber NVARCHAR(50) NOT NULL,
    Capacity INT NULL,
    Notes NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ItineraryVehicles PRIMARY KEY (Id),

    CONSTRAINT FK_ItineraryVehicles_Itineraries
        FOREIGN KEY (ItineraryId)
        REFERENCES FilmMaker.Itineraries(Id),

    CONSTRAINT FK_ItineraryVehicles_ItineraryDrivers
        FOREIGN KEY (DriverId)
        REFERENCES FilmMaker.ItineraryDrivers(Id)
);
GO