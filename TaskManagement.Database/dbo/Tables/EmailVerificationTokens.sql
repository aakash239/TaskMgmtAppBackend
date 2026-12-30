CREATE TABLE [dbo].[EmailVerificationtokens](
    [TokenId] INT IDENTITY(1,1) NOT NULL,
    [UserId] INT NOT NULL,

    [TokenHash] VARCHAR(64) NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
        CONSTRAINT [DF_EmailVerificationTokens_CreatedAt]
            DEFAULT (SYSUTCDATETIME()),

    [UsedAt] DATETIME2 NULL,
    [RevokedAt] DATETIME2 NULL,

    CONSTRAINT [PK_EmailVerificationTokens]
        PRIMARY KEY(TokenId),

    CONSTRAINT [FK_EmailVerification_Users]
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId]),

    CONSTRAINT [UQ_EmailVerificationTokens_TokenHash] 
        UNIQUE ([TokenHash]),

    CONSTRAINT [CK_EmailVerificationTokens_Expiration]
        CHECK ([ExpiresAt] > [CreatedAt])
);

GO

CREATE INDEX [IX_EmailVerificationTokens_UserId]
    ON [dbo].[EmailVerificationtokens]([UserId]);