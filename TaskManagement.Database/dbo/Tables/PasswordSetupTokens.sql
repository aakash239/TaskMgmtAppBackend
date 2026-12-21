CREATE TABLE [dbo].[PasswordSetupTokens]
(
    [TokenId] INT IDENTITY(1,1) NOT NULL,
    [UserId] INT NOT NULL,
    [TokenHash] VARCHAR(64) NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
        CONSTRAINT [DF_PasswordSetupTokens_CreatedAt]
            DEFAULT (SYSUTCDATETIME()),

    [UsedAt] DATETIME2 NULL,
    [RevokedAt] DATETIME2 NULL,

    CONSTRAINT [PK_PasswordSetupTokens]
        PRIMARY KEY ([TokenId]),

    CONSTRAINT [FK_PasswordSetupTokens]
        FOREIGN KEY ([UserId])
        REFERENCES [dbo].[Users]([UserId]),

    CONSTRAINT [UQ_PasswordSetupTokens_TokenHash]
        UNIQUE([TokenHash]),

    CONSTRAINT [CK_PasswordSetupTokens_Expiration]
        CHECK ([ExpiresAt] > [CreatedAt])
);

GO;

Create index [IX_PasswordSetupTokens_UserId]
    ON [dbo].[PasswordSetupTokens]([UserId]);