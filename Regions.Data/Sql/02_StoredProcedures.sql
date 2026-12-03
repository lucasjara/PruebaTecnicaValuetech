CREATE OR ALTER PROCEDURE dbo.usp_Region_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RegionId, Name
    FROM dbo.Region
    ORDER BY RegionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Region_GetById
    @RegionId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RegionId, Name
    FROM dbo.Region
    WHERE RegionId = @RegionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Commune_GetByRegionId
    @RegionId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CommuneId, RegionId, Name, AdditionalInformation
    FROM dbo.Commune
    WHERE RegionId = @RegionId
    ORDER BY CommuneId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Commune_GetById
    @RegionId  INT,
    @CommuneId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CommuneId, RegionId, Name, AdditionalInformation
    FROM dbo.Commune
    WHERE CommuneId = @CommuneId
      AND RegionId  = @RegionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Commune_UpdateAdditionalInformation
    @RegionId              INT,
    @CommuneId             INT,
    @AdditionalInformation XML
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AffectedRows INT = 0;

    MERGE dbo.Commune AS target
    USING (SELECT @CommuneId AS CommuneId, @RegionId AS RegionId) AS source
        ON target.CommuneId = source.CommuneId
       AND target.RegionId  = source.RegionId
    WHEN MATCHED THEN
        UPDATE SET AdditionalInformation = @AdditionalInformation;

    SET @AffectedRows = @@ROWCOUNT;

    SELECT @AffectedRows AS AffectedRows;
END;
GO