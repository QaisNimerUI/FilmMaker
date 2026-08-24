USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.BookingRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ProjectId BIGINT NOT NULL,
    ProductionCompanyId BIGINT NOT NULL,
    LocationId BIGINT NOT NULL,

    RequestedByUserId BIGINT NOT NULL,
    ProjectAssignmentId BIGINT NULL,
    RecipientUserId BIGINT NOT NULL,

    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,

    RequestDetails NVARCHAR(MAX) NULL,
    Status NVARCHAR(30) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_BookingRequests PRIMARY KEY (Id),

    CONSTRAINT FK_BookingRequests_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id),

    CONSTRAINT FK_BookingRequests_ProductionCompanies
        FOREIGN KEY (ProductionCompanyId)
        REFERENCES FilmMaker.ProductionCompanyProfiles(Id),

    CONSTRAINT FK_BookingRequests_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id),

    CONSTRAINT FK_BookingRequests_Users_RequestedBy
        FOREIGN KEY (RequestedByUserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_BookingRequests_ProjectAssignments
        FOREIGN KEY (ProjectAssignmentId)
        REFERENCES FilmMaker.ProjectLocationManagerAssignments(Id),

    CONSTRAINT FK_BookingRequests_Users_Recipient
        FOREIGN KEY (RecipientUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.VisitRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ProjectId BIGINT NOT NULL,
    ProductionCompanyId BIGINT NOT NULL,
    LocationId BIGINT NOT NULL,

    RequestedByUserId BIGINT NOT NULL,
    ProjectAssignmentId BIGINT NULL,
    RecipientUserId BIGINT NOT NULL,

    RequestedDate DATETIME2 NOT NULL,
    RequestDetails NVARCHAR(MAX) NULL,

    Status NVARCHAR(30) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_VisitRequests PRIMARY KEY (Id),

    CONSTRAINT FK_VisitRequests_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id),

    CONSTRAINT FK_VisitRequests_ProductionCompanies
        FOREIGN KEY (ProductionCompanyId)
        REFERENCES FilmMaker.ProductionCompanyProfiles(Id),

    CONSTRAINT FK_VisitRequests_Locations
        FOREIGN KEY (LocationId)
        REFERENCES FilmMaker.Locations(Id),

    CONSTRAINT FK_VisitRequests_Users_RequestedBy
        FOREIGN KEY (RequestedByUserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_VisitRequests_ProjectAssignments
        FOREIGN KEY (ProjectAssignmentId)
        REFERENCES FilmMaker.ProjectLocationManagerAssignments(Id),

    CONSTRAINT FK_VisitRequests_Users_Recipient
        FOREIGN KEY (RecipientUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO