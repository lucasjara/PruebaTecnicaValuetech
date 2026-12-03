IF OBJECT_ID(N'dbo.Region', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Region
    (
        RegionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Region PRIMARY KEY,
        Name     NVARCHAR(128) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.Commune', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Commune
    (
        CommuneId               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Commune PRIMARY KEY,
        RegionId                INT NOT NULL,
        Name                    NVARCHAR(128) NOT NULL,
        AdditionalInformation   XML NULL,
        CONSTRAINT FK_Commune_Region FOREIGN KEY (RegionId) REFERENCES dbo.Region (RegionId)
    );

    CREATE INDEX IX_Commune_RegionId ON dbo.Commune (RegionId);
END;