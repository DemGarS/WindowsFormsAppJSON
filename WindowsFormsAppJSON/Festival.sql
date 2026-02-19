-- Festival.sql
-- Скрипт для создания БД Festival и таблиц Activity / User / Event
-- (подходит для MS SQL Server / SQL Express)

IF DB_ID(N'Festival') IS NULL
BEGIN
    CREATE DATABASE Festival;
END
GO

USE Festival;
GO

IF OBJECT_ID(N'dbo.Activity', N'U') IS NOT NULL DROP TABLE dbo.Activity;
IF OBJECT_ID(N'dbo.[User]', N'U') IS NOT NULL DROP TABLE dbo.[User];
IF OBJECT_ID(N'dbo.Event', N'U') IS NOT NULL DROP TABLE dbo.Event;
GO

CREATE TABLE dbo.Event
(
    ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL
);
GO

CREATE TABLE dbo.[User]
(
    ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SurName NVARCHAR(50) NULL,
    FirstName NVARCHAR(50) NULL,
    Patronymic NVARCHAR(50) NULL,
    DateOfBirth DATE NULL,
    GenderID INT NULL
);
GO

CREATE TABLE dbo.Activity
(
    ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Day INT NOT NULL,
    [Time] TIME(7) NOT NULL,
    EventPlanID INT NOT NULL,
    ModeratorID INT NOT NULL,
    GroupsJury NVARCHAR(MAX) NOT NULL
);
GO

ALTER TABLE dbo.Activity
ADD CONSTRAINT FK_Activity_Event FOREIGN KEY (EventPlanID) REFERENCES dbo.Event(ID);
GO

ALTER TABLE dbo.Activity
ADD CONSTRAINT FK_Activity_User FOREIGN KEY (ModeratorID) REFERENCES dbo.[User](ID);
GO

-- Минимальные тестовые данные
INSERT INTO dbo.Event(Title) VALUES (N'Festival 2026');

INSERT INTO dbo.[User](SurName, FirstName, Patronymic, DateOfBirth, GenderID) VALUES
(N'Иванов', N'Иван', N'Иванович', '2000-01-01', 1),
(N'Петрова', N'Анна', N'Сергеевна', '2001-05-12', 2),
(N'Сидоров', N'Павел', N'Алексеевич', '1999-11-03', 1),
(N'Кузнецова', N'Мария', N'Игоревна', '2002-08-20', 2);

-- 1 активность (GroupsJury = [2,3])
INSERT INTO dbo.Activity(Title, Day, [Time], EventPlanID, ModeratorID, GroupsJury)
VALUES (N'Открытие', 1, '10:00:00', 1, 1, N'[2,3]');
GO
