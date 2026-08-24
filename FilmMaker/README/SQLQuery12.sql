USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.VerificationRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,
    ReviewedByAdminId BIGINT NULL,

    IdentityDocumentUrl NVARCHAR(500) NOT NULL,
    IbanDocumentUrl NVARCHAR(500) NOT NULL,

    Status NVARCHAR(30) NOT NULL
        CONSTRAINT DF_VerificationRequests_Status DEFAULT N'Pending',

    SubmittedAt DATETIME2 NOT NULL
        CONSTRAINT DF_VerificationRequests_SubmittedAt DEFAULT GETDATE(),

    ReviewedAt DATETIME2 NULL,
    RejectionReason NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_VerificationRequests_CreatedAt DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL
        CONSTRAINT DF_VerificationRequests_IsActive DEFAULT 1,

    CONSTRAINT PK_VerificationRequests
        PRIMARY KEY (Id),

    CONSTRAINT FK_VerificationRequests_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id),

    CONSTRAINT FK_VerificationRequests_AdminProfiles
        FOREIGN KEY (ReviewedByAdminId)
        REFERENCES FilmMaker.AdminProfiles(UserId),

    CONSTRAINT CK_VerificationRequests_Status
        CHECK
        (
            Status IN
            (
                N'Pending',
                N'Approved',
                N'Rejected'
            )
        )
);
GO