-- Campus One Digital Academy - Database setup script
-- Run this in SQL Server Management Studio (SQLEXPRESS) before running the application.

IF DB_ID('Student') IS NULL
    CREATE DATABASE Student;
GO

USE Student;
GO

IF OBJECT_ID('dbo.Registration') IS NULL
CREATE TABLE dbo.Registration (
    regNo       INT PRIMARY KEY,
    firstName   VARCHAR(50),
    lastName    VARCHAR(50),
    dateOfBirth DATETIME,
    gender      VARCHAR(50),
    address     VARCHAR(50),
    email       VARCHAR(50),
    mobilePhone BIGINT,
    homePhone   BIGINT,
    parentName  VARCHAR(50),
    nic         VARCHAR(50),
    contactNo   BIGINT
);
GO

IF OBJECT_ID('dbo.Login') IS NULL
CREATE TABLE dbo.Login (
    username VARCHAR(50),
    password VARCHAR(50)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Login WHERE username = 'Admin')
    INSERT INTO dbo.Login VALUES ('Admin', 'Campusone@123');
GO
