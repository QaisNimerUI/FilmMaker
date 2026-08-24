USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Services
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ServiceProviderId BIGINT NOT NULL,
    ServiceTypeId BIGINT NOT NULL,

    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    StartingPrice DECIMAL(18,2) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Services PRIMARY KEY (Id),

    CONSTRAINT FK_Services_ServiceProviderProfiles
        FOREIGN KEY (ServiceProviderId)
        REFERENCES FilmMaker.ServiceProviderProfiles(Id),

    CONSTRAINT FK_Services_ServiceTypes
        FOREIGN KEY (ServiceTypeId)
        REFERENCES FilmMaker.ServiceTypes(Id)
);
GO

CREATE TABLE FilmMaker.ServiceImages
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ServiceId BIGINT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,
    DisplayOrder INT NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 0,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceImages PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceImages_Services
        FOREIGN KEY (ServiceId)
        REFERENCES FilmMaker.Services(Id)
);
GO

CREATE TABLE FilmMaker.ServiceRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ProjectId BIGINT NOT NULL,
    ProductionCompanyId BIGINT NOT NULL,
    LocationId BIGINT NOT NULL,
    ServiceTypeId BIGINT NOT NULL,

    RequestedByUserId BIGINT NOT NULL,
    ProjectAssignmentId BIGINT NULL,
    AssignedLocationManagerId BIGINT NULL,

    RequestDetails NVARCHAR(MAX) NULL,
    StartDate DATE NULL,
    EndDate DATE NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceRequests PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceRequests_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id),

    CONSTRAINT FK_ServiceRequests_ProductionCompanyProfiles
        FOREIGN KEY (ProductionCompanyId)
        REFERENCES FilmMaker.ProductionCompanyProfiles(Id),

    CONSTRAINT FK_ServiceRequests_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id),

    CONSTRAINT FK_ServiceRequests_ServiceTypes
        FOREIGN KEY (ServiceTypeId)
        REFERENCES FilmMaker.ServiceTypes(Id),

    CONSTRAINT FK_ServiceRequests_Users
        FOREIGN KEY (RequestedByUserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_ServiceRequests_ProjectAssignments
        FOREIGN KEY (ProjectAssignmentId)
        REFERENCES FilmMaker.ProjectLocationManagerAssignments(Id),

    CONSTRAINT FK_ServiceRequests_LocationManagerProfiles
        FOREIGN KEY (AssignedLocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id)
);
GO

CREATE TABLE FilmMaker.ServiceProviderRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ServiceRequestId BIGINT NOT NULL,
    ServiceProviderId BIGINT NOT NULL,
    ServiceId BIGINT NOT NULL,

    SentByUserId BIGINT NOT NULL,
    SentByRole NVARCHAR(50) NOT NULL,

    Status NVARCHAR(30) NOT NULL,
    SentAt DATETIME2 NOT NULL,
    RespondedAt DATETIME2 NULL,
    RejectionReason NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceProviderRequests PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceProviderRequests_ServiceRequests
        FOREIGN KEY (ServiceRequestId)
        REFERENCES FilmMaker.ServiceRequests(Id),

    CONSTRAINT FK_ServiceProviderRequests_ServiceProviderProfiles
        FOREIGN KEY (ServiceProviderId)
        REFERENCES FilmMaker.ServiceProviderProfiles(Id),

    CONSTRAINT FK_ServiceProviderRequests_Services
        FOREIGN KEY (ServiceId)
        REFERENCES FilmMaker.Services(Id),

    CONSTRAINT FK_ServiceProviderRequests_Users
        FOREIGN KEY (SentByUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.ServiceBookings
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ServiceRequestId BIGINT NOT NULL,
    ServiceProviderId BIGINT NOT NULL,
    ServiceId BIGINT NOT NULL,
    ProjectId BIGINT NOT NULL,
    LocationId BIGINT NOT NULL,

    StartDate DATE NULL,
    EndDate DATE NULL,
    AgreedPrice DECIMAL(18,2) NULL,
    Status NVARCHAR(30) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ServiceBookings PRIMARY KEY (Id),

    CONSTRAINT FK_ServiceBookings_ServiceRequests
        FOREIGN KEY (ServiceRequestId)
        REFERENCES FilmMaker.ServiceRequests(Id),

    CONSTRAINT FK_ServiceBookings_ServiceProviderProfiles
        FOREIGN KEY (ServiceProviderId)
        REFERENCES FilmMaker.ServiceProviderProfiles(Id),

    CONSTRAINT FK_ServiceBookings_Services
        FOREIGN KEY (ServiceId)
        REFERENCES FilmMaker.Services(Id),

    CONSTRAINT FK_ServiceBookings_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id),

    CONSTRAINT FK_ServiceBookings_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id)
);
GO