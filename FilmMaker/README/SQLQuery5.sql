USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Locations
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationOwnerId BIGINT NOT NULL,
    LocationTypeId BIGINT NOT NULL,
    CityId BIGINT NOT NULL,

    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Address NVARCHAR(500) NULL,

    Latitude DECIMAL(9,6) NULL,
    Longitude DECIMAL(9,6) NULL,

    DailyPrice DECIMAL(18,2) NULL,
    HourlyPrice DECIMAL(18,2) NULL,

    IsThisLocationPublic BIT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Locations PRIMARY KEY (Id),

    CONSTRAINT FK_Locations_LocationOwnerProfiles
        FOREIGN KEY (LocationOwnerId)
        REFERENCES FilmMaker.LocationOwnerProfiles(Id),

    CONSTRAINT FK_Locations_LocationTypes
        FOREIGN KEY (LocationTypeId)
        REFERENCES FilmMaker.LocationTypes(Id),

    CONSTRAINT FK_Locations_Cities
        FOREIGN KEY (CityId)
        REFERENCES FilmMaker.Cities(Id)
);
GO

CREATE TABLE FilmMaker.LocationMedia
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationId BIGINT NOT NULL,
    FileUrl NVARCHAR(500) NOT NULL,
    MediaType NVARCHAR(20) NOT NULL,
    DisplayOrder INT NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 0,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationMedia PRIMARY KEY (Id),

    CONSTRAINT FK_LocationMedia_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id)
);
GO

CREATE TABLE FilmMaker.LocationManagementAssignments
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    LocationManagerId BIGINT NOT NULL,
    LocationId BIGINT NOT NULL,

    RequestMessage NVARCHAR(MAX) NULL,
    Status NVARCHAR(30) NOT NULL,

    RequestedAt DATETIME2 NOT NULL,
    ApprovedAt DATETIME2 NULL,
    RejectedAt DATETIME2 NULL,

    ApprovedByOwnerId BIGINT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_LocationManagementAssignments PRIMARY KEY (Id),

    CONSTRAINT FK_LocationManagementAssignments_LocationManagers
        FOREIGN KEY (LocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id),

    CONSTRAINT FK_LocationManagementAssignments_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id),

    CONSTRAINT FK_LocationManagementAssignments_LocationOwners
        FOREIGN KEY (ApprovedByOwnerId)
        REFERENCES FilmMaker.LocationOwnerProfiles(Id)
);
GO