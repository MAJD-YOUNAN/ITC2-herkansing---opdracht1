IF OBJECT_ID('dbo.TrainerPloeg', 'U') IS NOT NULL DROP TABLE dbo.TrainerPloeg;
IF OBJECT_ID('dbo.Trainer', 'U') IS NOT NULL DROP TABLE dbo.Trainer;
GO

CREATE TABLE dbo.Trainer
(
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Voornaam   NVARCHAR(100) NOT NULL,
    Naam       NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.TrainerPloeg
(
    PloegId   INT NOT NULL,
    TrainerId INT NOT NULL,
    CONSTRAINT PK_TrainerPloeg PRIMARY KEY (PloegId, TrainerId),
    CONSTRAINT FK_TrainerPloeg_Ploeg   FOREIGN KEY (PloegId)   REFERENCES dbo.Ploeg(Id)   ON DELETE CASCADE,
    CONSTRAINT FK_TrainerPloeg_Trainer FOREIGN KEY (TrainerId) REFERENCES dbo.Trainer(Id) ON DELETE CASCADE
);
GO


WITH n AS
(
    SELECT TOP (120) ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS i
    FROM sys.all_objects
)
INSERT dbo.Trainer (Voornaam, Naam)
SELECT
    CONCAT('Trainer', i) AS Voornaam,
    CASE WHEN i % 5 = 0 THEN 'Janssens'
         WHEN i % 5 = 1 THEN 'Peeters'
         WHEN i % 5 = 2 THEN 'Willems'
         WHEN i % 5 = 3 THEN 'De Smet'
         ELSE 'Maes' END AS Naam
FROM n;
GO
