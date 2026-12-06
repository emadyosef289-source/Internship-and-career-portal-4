IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [CompanyProfiles] (
    [CompanyId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Website] nvarchar(max) NOT NULL,
    [Contact] nvarchar(max) NOT NULL,
    [VerificationStatus] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CompanyProfiles] PRIMARY KEY ([CompanyId])
);

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [AccountStatus] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);

CREATE TABLE [Administrators] (
    [AdminId] int NOT NULL,
    CONSTRAINT [PK_Administrators] PRIMARY KEY ([AdminId]),
    CONSTRAINT [FK_Administrators_Users_AdminId] FOREIGN KEY ([AdminId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE TABLE [Recruiters] (
    [RecruiterId] int NOT NULL,
    [CompanyId] int NULL,
    [CompanyProfileCompanyId] int NULL,
    CONSTRAINT [PK_Recruiters] PRIMARY KEY ([RecruiterId]),
    CONSTRAINT [FK_Recruiters_CompanyProfiles_CompanyProfileCompanyId] FOREIGN KEY ([CompanyProfileCompanyId]) REFERENCES [CompanyProfiles] ([CompanyId]),
    CONSTRAINT [FK_Recruiters_Users_RecruiterId] FOREIGN KEY ([RecruiterId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE TABLE [Students] (
    [StudentId] int NOT NULL,
    [Major] nvarchar(max) NOT NULL,
    [Skills] nvarchar(max) NOT NULL,
    [GraduationYear] int NOT NULL,
    [Summary] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Students] PRIMARY KEY ([StudentId]),
    CONSTRAINT [FK_Students_Users_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE TABLE [CVs] (
    [CVId] int NOT NULL IDENTITY,
    [StudentId] int NOT NULL,
    [FileName] nvarchar(max) NOT NULL,
    [FilePath] nvarchar(max) NOT NULL,
    [UploadedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_CVs] PRIMARY KEY ([CVId]),
    CONSTRAINT [FK_CVs_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([StudentId]) ON DELETE CASCADE
);

CREATE INDEX [IX_CVs_StudentId] ON [CVs] ([StudentId]);

CREATE INDEX [IX_Recruiters_CompanyProfileCompanyId] ON [Recruiters] ([CompanyProfileCompanyId]);

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261205210737_InitialCreate', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [InternshipListings] (
    [ListingId] int NOT NULL IDENTITY,
    [CompanyId] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NOT NULL,
    [Eligibility] nvarchar(max) NOT NULL,
    [Skills] nvarchar(max) NOT NULL,
    [JobType] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Deadline] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_InternshipListings] PRIMARY KEY ([ListingId]),
    CONSTRAINT [FK_InternshipListings_CompanyProfiles_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [CompanyProfiles] ([CompanyId]) ON DELETE CASCADE
);

CREATE TABLE [Applications] (
    [ApplicationId] int NOT NULL IDENTITY,
    [StudentId] int NOT NULL,
    [ListingId] int NOT NULL,
    [CVId] int NOT NULL,
    [AppliedAt] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CoverNote] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Applications] PRIMARY KEY ([ApplicationId]),
    CONSTRAINT [FK_Applications_CVs_CVId] FOREIGN KEY ([CVId]) REFERENCES [CVs] ([CVId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Applications_InternshipListings_ListingId] FOREIGN KEY ([ListingId]) REFERENCES [InternshipListings] ([ListingId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Applications_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([StudentId]) ON DELETE CASCADE
);

CREATE INDEX [IX_Applications_CVId] ON [Applications] ([CVId]);

CREATE INDEX [IX_Applications_ListingId] ON [Applications] ([ListingId]);

CREATE UNIQUE INDEX [IX_Applications_StudentId_ListingId] ON [Applications] ([StudentId], [ListingId]);

CREATE INDEX [IX_InternshipListings_CompanyId] ON [InternshipListings] ([CompanyId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261205224942_AddInternshipsAndApplications', N'10.0.0');

COMMIT;
GO

