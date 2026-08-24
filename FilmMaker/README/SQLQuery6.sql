USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Projects
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ProductionCompanyId BIGINT NOT NULL,
    ProjectTypeId BIGINT NOT NULL,

    ProjectName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,

    StartDate DATE NULL,
    EndDate DATE NULL,

    Status NVARCHAR(30) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Projects PRIMARY KEY (Id),

    CONSTRAINT FK_Projects_ProductionCompanyProfiles
        FOREIGN KEY (ProductionCompanyId)
        REFERENCES FilmMaker.ProductionCompanyProfiles(Id),

    CONSTRAINT FK_Projects_ProjectTypes
        FOREIGN KEY (ProjectTypeId)
        REFERENCES FilmMaker.ProjectTypes(Id)
);
GO

CREATE TABLE FilmMaker.ProjectLocationManagerAssignments
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ProjectId BIGINT NOT NULL,
    LocationManagerId BIGINT NOT NULL,
    AssignedByProductionCompanyId BIGINT NOT NULL,

    Status NVARCHAR(30) NOT NULL,
    AssignmentMessage NVARCHAR(MAX) NULL,

    AssignedAt DATETIME2 NOT NULL,
    RespondedAt DATETIME2 NULL,
    AcceptedAt DATETIME2 NULL,
    RejectedAt DATETIME2 NULL,
    EndedAt DATETIME2 NULL,

    RejectionReason NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ProjectLocationManagerAssignments PRIMARY KEY (Id),

    CONSTRAINT FK_ProjectLocationManagerAssignments_Projects
        FOREIGN KEY (ProjectId)
        REFERENCES FilmMaker.Projects(Id),

    CONSTRAINT FK_ProjectLocationManagerAssignments_LocationManagerProfiles
        FOREIGN KEY (LocationManagerId)
        REFERENCES FilmMaker.LocationManagerProfiles(Id),

    CONSTRAINT FK_ProjectLocationManagerAssignments_ProductionCompanyProfiles
        FOREIGN KEY (AssignedByProductionCompanyId)
        REFERENCES FilmMaker.ProductionCompanyProfiles(Id)
);
GO