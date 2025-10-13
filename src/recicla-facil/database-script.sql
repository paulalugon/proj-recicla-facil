-- Script de criação do banco de dados Recicla Fácil
CREATE TABLE [dbo].[Addresses] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Street] NVARCHAR(150) NOT NULL,
    [Number] NVARCHAR(10) NOT NULL,
    [Neighborhood] NVARCHAR(50) NOT NULL,
    [Complement] NVARCHAR(50) NULL,
    [State] NVARCHAR(2) NOT NULL,
    [City] NVARCHAR(100) NOT NULL,
    [PostalCode] NVARCHAR(10) NOT NULL,
    [Latitude] DECIMAL(10,8) NOT NULL,
    [Longitude] DECIMAL(11,8) NOT NULL
);

CREATE TABLE [dbo].[Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(450) NOT NULL,
    [Password] NVARCHAR(MAX) NOT NULL,
    [Document] NVARCHAR(14) NOT NULL,
    [DocumentType] NVARCHAR(10) NOT NULL,
    [UserType] NVARCHAR(MAX) NOT NULL,
    [Phone] NVARCHAR(30) NULL,
    [AddressId] INT NOT NULL,
    [Points] INT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Users_Addresses FOREIGN KEY ([AddressId]) REFERENCES [dbo].[Addresses]([Id])
);

CREATE UNIQUE INDEX IX_Users_Email ON [dbo].[Users]([Email]);
CREATE UNIQUE INDEX IX_Users_Document ON [dbo].[Users]([Document]);

CREATE TABLE [dbo].[Organizations] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(MAX) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [OwnerId] INT NOT NULL,
    CONSTRAINT FK_Organizations_Users FOREIGN KEY ([OwnerId]) REFERENCES [dbo].[Users]([Id])
);

CREATE TABLE [dbo].[Materials] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(MAX) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL
);

INSERT INTO [dbo].[Materials] ([Name], [Description]) VALUES
('Papel', 'Papelão, jornais, revistas'),
('Plástico', 'Garrafas PET, sacolas, embalagens'),
('Metal', 'Latas de alumínio, ferro'),
('Vidro', 'Garrafas, potes, vidros em geral'),
('Eletrônicos', 'Computadores, celulares, baterias');

CREATE TABLE [dbo].[RecyclingStations] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(MAX) NOT NULL,
    [AddressId] INT NOT NULL,
    [Phone] NVARCHAR(30) NULL,
    [Instructions] NVARCHAR(MAX) NULL,
    [OrganizationId] INT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_RecyclingStations_Addresses FOREIGN KEY ([AddressId]) REFERENCES [dbo].[Addresses]([Id]),
    CONSTRAINT FK_RecyclingStations_Organizations FOREIGN KEY ([OrganizationId]) REFERENCES [dbo].[Organizations]([Id])
);

CREATE TABLE [dbo].[RecyclingStationMaterials] (
    [RecyclingStationId] INT NOT NULL,
    [MaterialId] INT NOT NULL,
    [PointsPerKg] DECIMAL(5,2) NOT NULL DEFAULT 1.0,
    PRIMARY KEY ([RecyclingStationId], [MaterialId]),
    CONSTRAINT FK_RecyclingStationMaterials_Stations FOREIGN KEY ([RecyclingStationId]) REFERENCES [dbo].[RecyclingStations]([Id]) ON DELETE CASCADE,
    CONSTRAINT FK_RecyclingStationMaterials_Materials FOREIGN KEY ([MaterialId]) REFERENCES [dbo].[Materials]([Id])
);

CREATE TABLE [dbo].[GarbageCollections] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [RecyclingStationId] INT NOT NULL,
    [UserId] INT NOT NULL,
    [Date] DATE NOT NULL,
    [Note] NVARCHAR(MAX) NULL,
    [Points] INT NOT NULL DEFAULT 0,
    [Status] NVARCHAR(MAX) NOT NULL DEFAULT 'PENDING',
    [ConfirmationStaffId] INT NULL,
    [ConfirmationDate] DATETIME2 NULL,
    [ConfirmationNote] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_GarbageCollections_Stations FOREIGN KEY ([RecyclingStationId]) REFERENCES [dbo].[RecyclingStations]([Id]),
    CONSTRAINT FK_GarbageCollections_Users FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]),
    CONSTRAINT FK_GarbageCollections_Staff FOREIGN KEY ([ConfirmationStaffId]) REFERENCES [dbo].[Users]([Id])
);

CREATE TABLE [dbo].[GarbageCollectionMaterials] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [GarbageCollectionId] INT NOT NULL,
    [MaterialId] INT NOT NULL,
    [WeightKg] DECIMAL(8,2) NOT NULL,
    [Points] INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_GarbageCollectionMaterials_Collections FOREIGN KEY ([GarbageCollectionId]) REFERENCES [dbo].[GarbageCollections]([Id]) ON DELETE CASCADE,
    CONSTRAINT FK_GarbageCollectionMaterials_Materials FOREIGN KEY ([MaterialId]) REFERENCES [dbo].[Materials]([Id])
);

CREATE TABLE [dbo].[GarbageCollectionFeedbacks] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [GarbageCollectionId] INT NOT NULL,
    [Comment] NVARCHAR(MAX) NOT NULL,
    [Rating] INT NOT NULL,
    CONSTRAINT FK_GarbageCollectionFeedbacks_Collections FOREIGN KEY ([GarbageCollectionId]) REFERENCES [dbo].[GarbageCollections]([Id]) ON DELETE CASCADE
);
GO
