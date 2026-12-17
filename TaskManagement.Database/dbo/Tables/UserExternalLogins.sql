CREATE TABLE [dbo].[UserExternalLogins](
    [ExternalLoginId] INT IDENTITY(1,1) NOT NULL,
    [UserId] INT NOT NULL,
    [Provider] NVARCHAR(50) NOT NULL,
    [ProviderUserId] NVARCHAR(255) COLLATE Latin1_General_100_BIN2 NOT NULL,

    [CreatedAt] DATETIME2 NOT NULL
        CONSTRAINT [DF_UserExternalLogins_CreatedAt]
        DEFAULT(SYSUTCDATETIME()),

    CONSTRAINT [PK_UserExternalLogins]
        PRIMARY KEY ([ExternalLoginId]),

    CONSTRAINT [FK_UserExternalLogins_Users]
        FOREIGN KEY ([UserId])
        REFERENCES [dbo].[Users]([UserId])
        ON DELETE CASCADE,

    CONSTRAINT [UQ_UserExternalLogins_Provider_ProviderUserId]
        UNIQUE ([Provider], [ProviderUserId]),

    CONSTRAINT [UQ_UserExternalLogins_UserId_Provider]
        UNIQUE ([UserId], [Provider])
);