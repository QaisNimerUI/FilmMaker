USE FilmMakerDb_Dev;
GO

CREATE TABLE FilmMaker.Conversations
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Conversations PRIMARY KEY (Id)
);
GO

CREATE TABLE FilmMaker.ConversationParticipants
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ConversationId BIGINT NOT NULL,
    UserId BIGINT NOT NULL,

    JoinedAt DATETIME2 NOT NULL,
    LeftAt DATETIME2 NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ConversationParticipants PRIMARY KEY (Id),

    CONSTRAINT FK_ConversationParticipants_Conversations
        FOREIGN KEY (ConversationId)
        REFERENCES FilmMaker.Conversations(Id),

    CONSTRAINT FK_ConversationParticipants_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.Messages
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    ConversationId BIGINT NOT NULL,
    SenderUserId BIGINT NOT NULL,

    MessageContent NVARCHAR(MAX) NOT NULL,
    SentAt DATETIME2 NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Messages PRIMARY KEY (Id),

    CONSTRAINT FK_Messages_Conversations
        FOREIGN KEY (ConversationId)
        REFERENCES FilmMaker.Conversations(Id),

    CONSTRAINT FK_Messages_Users
        FOREIGN KEY (SenderUserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.Notifications
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,

    NotificationType NVARCHAR(100) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,

    RelatedEntityType NVARCHAR(100) NULL,
    RelatedEntityId BIGINT NULL,

    IsRead BIT NOT NULL DEFAULT 0,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_Notifications PRIMARY KEY (Id),

    CONSTRAINT FK_Notifications_Users
        FOREIGN KEY (UserId)
        REFERENCES FilmMaker.Users(Id)
);
GO

CREATE TABLE FilmMaker.ModerationActions
(
    Id BIGINT IDENTITY(1,1) NOT NULL,

    AdminId BIGINT NOT NULL,

    TargetEntityType NVARCHAR(100) NOT NULL,
    TargetEntityId BIGINT NOT NULL,

    ActionType NVARCHAR(50) NOT NULL,
    Reason NVARCHAR(MAX) NULL,

    CreatedBy BIGINT NULL,
    UpdatedBy BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_ModerationActions PRIMARY KEY (Id),

    CONSTRAINT FK_ModerationActions_AdminProfiles
        FOREIGN KEY (AdminId)
        REFERENCES FilmMaker.AdminProfiles(Id)
);
GO