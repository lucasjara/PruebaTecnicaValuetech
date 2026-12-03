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

CREATE OR ALTER PROCEDURE dbo.usp_District_GetByRegionId
    @RegionId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DistrictId, RegionId, Name, AdditionalInformation
    FROM dbo.District
    WHERE RegionId = @RegionId
    ORDER BY DistrictId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_District_GetById
    @RegionId  INT,
    @DistrictId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DistrictId, RegionId, Name, AdditionalInformation
    FROM dbo.District
    WHERE DistrictId = @DistrictId
      AND RegionId  = @RegionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_District_UpdateAdditionalInformation
    @RegionId              INT,
    @DistrictId             INT,
    @AdditionalInformation XML
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AffectedRows INT = 0;

    MERGE dbo.District AS target
    USING (SELECT @DistrictId AS DistrictId, @RegionId AS RegionId) AS source
        ON target.DistrictId = source.DistrictId
       AND target.RegionId  = source.RegionId
    WHEN MATCHED THEN
        UPDATE SET AdditionalInformation = @AdditionalInformation;

    SET @AffectedRows = @@ROWCOUNT;

    SELECT @AffectedRows AS AffectedRows;
END;
GO