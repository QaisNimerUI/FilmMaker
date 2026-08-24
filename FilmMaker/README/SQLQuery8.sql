USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.DigitalContracts
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    BookingRequestId BIGINT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_DigitalContracts PRIMARY KEY (Id),

    CONSTRAINT FK_DigitalContracts_BookingRequests
        FOREIGN KEY (BookingRequestId)
        REFERENCES FilmMaker.BookingRequests(Id)
);
GO

CREATE TABLE FilmMaker.ContractApprovals
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ContractId BIGINT NOT NULL,
    UserId BIGINT NOT NULL,
    PartyRole NVARCHAR(50) NOT NULL,
    ApprovalStatus NVARCHAR(30) NOT NULL,
    ApprovedAt DATETIME2 NULL,
    RejectionReason NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ContractApprovals PRIMARY KEY (Id),

    CONSTRAINT FK_ContractApprovals_DigitalContracts
        FOREIGN KEY (ContractId)
        REFERENCES FilmMaker.DigitalContracts(Id),

    CONSTRAINT FK_ContractApprovals_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.Payments
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ContractId BIGINT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Payments PRIMARY KEY (Id),

    CONSTRAINT FK_Payments_DigitalContracts
        FOREIGN KEY (ContractId)
        REFERENCES FilmMaker.DigitalContracts(Id)
);
GO

CREATE TABLE FilmMaker.EscrowTransactions
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    PaymentId BIGINT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    HeldAt DATETIME2 NULL,
    ReleasedAt DATETIME2 NULL,
    RefundedAt DATETIME2 NULL,
    RecipientUserId BIGINT NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_EscrowTransactions PRIMARY KEY (Id),

    CONSTRAINT FK_EscrowTransactions_Payments
        FOREIGN KEY (PaymentId)
        REFERENCES FilmMaker.Payments(Id),

    CONSTRAINT FK_EscrowTransactions_Users
        FOREIGN KEY (RecipientUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.CancellationRequests
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    BookingRequestId BIGINT NOT NULL,
    RequestedByUserId BIGINT NOT NULL,
    Reason NVARCHAR(MAX) NULL,
    RequestedAt DATETIME2 NOT NULL,
    CancellationStatus NVARCHAR(30) NOT NULL,
    RefundAmount DECIMAL(18,2) NULL,
    DeductedAmount DECIMAL(18,2) NULL,
    ProcessedAt DATETIME2 NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_CancellationRequests PRIMARY KEY (Id),

    CONSTRAINT FK_CancellationRequests_BookingRequests
        FOREIGN KEY (BookingRequestId)
        REFERENCES FilmMaker.BookingRequests(Id),

    CONSTRAINT FK_CancellationRequests_Users
        FOREIGN KEY (RequestedByUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO