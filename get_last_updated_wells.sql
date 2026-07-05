WITH RankedWells AS (
    SELECT 
        p.Name AS PlatformName,
        w.Id AS Id,
        w.PlatformId AS PlatformId,
        w.Name AS UniqueName,
        w.Latitude AS Latitude,
        w.Longitude AS Longitude,
        w.CreatedAt AS CreatedAt,
        w.UpdatedAt AS UpdatedAt,
        ROW_NUMBER() OVER (PARTITION BY w.PlatformId ORDER BY w.UpdatedAt DESC) AS RowNum
    FROM Platforms p
    INNER JOIN Wells w ON p.Id = w.PlatformId
)
SELECT 
    PlatformName,
    Id,
    PlatformId,
    UniqueName,
    Latitude,
    Longitude,
    CreatedAt,
    UpdatedAt
FROM RankedWells
WHERE RowNum = 1;