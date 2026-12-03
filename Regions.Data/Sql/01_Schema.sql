IF OBJECT_ID(N'dbo.Region', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Region
    (
        RegionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Region PRIMARY KEY,
        Name     NVARCHAR(128) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.District', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.District
    (
        DistrictId               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_District PRIMARY KEY,
        RegionId                INT NOT NULL,
        Name                    NVARCHAR(128) NOT NULL,
        AdditionalInformation   XML NULL,
        CONSTRAINT FK_District_Region FOREIGN KEY (RegionId) REFERENCES dbo.Region (RegionId)
    );

    CREATE INDEX IX_District_RegionId ON dbo.District (RegionId);
END;