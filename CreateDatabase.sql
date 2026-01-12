-- Database Creation Script for HCAMiniEHR

-- Note: The database is created by EF Core, but here is the script to create the schema and objects manually if needed.
-- CREATE DATABASE HCAMiniProject;
-- GO
-- USE HCAMiniProject;
-- GO

-- Create Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Healthcare')
BEGIN
    EXEC('CREATE SCHEMA [Healthcare]')
END
GO

-- Note: The tables are created by EF Core. If you need to create them manually, use the following:
/*
CREATE TABLE [Healthcare].[Patient] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [DOB] datetime2 NOT NULL,
    [Gender] nvarchar(20) NOT NULL,
    [ContactInfo] nvarchar(200) NULL,
    CONSTRAINT [PK_Patient] PRIMARY KEY ([Id])
);

CREATE TABLE [Healthcare].[Appointment] (
    [Id] int NOT NULL IDENTITY,
    [PatientId] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [Reason] nvarchar(500) NOT NULL,
    [DoctorName] nvarchar(100) NULL,
    CONSTRAINT [PK_Appointment] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Appointment_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Healthcare].[Patient] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Healthcare].[LabOrder] (
    [Id] int NOT NULL IDENTITY,
    [AppointmentId] int NOT NULL,
    [TestName] nvarchar(200) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    CONSTRAINT [PK_LabOrder] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LabOrder_Appointment_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Healthcare].[Appointment] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Healthcare].[AuditLog] (
    [Id] int NOT NULL IDENTITY,
    [Action] nvarchar(50) NOT NULL,
    [TableName] nvarchar(100) NOT NULL,
    [RecordId] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [Details] nvarchar(1000) NULL,
    CONSTRAINT [PK_AuditLog] PRIMARY KEY ([Id])
);
*/

-- Create Stored Procedure: CreateAppointment
CREATE OR ALTER PROCEDURE [Healthcare].[sp_CreateAppointment]
    @PatientId int,
    @Date datetime2,
    @Reason nvarchar(500),
    @DoctorName nvarchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [Healthcare].[Appointment] ([PatientId], [Date], [Reason], [DoctorName])
    VALUES (@PatientId, @Date, @Reason, @DoctorName);
    
    SELECT CAST(SCOPE_IDENTITY() as int);
END
GO

-- Create Trigger: AuditLog for Appointment Table
CREATE OR ALTER TRIGGER [Healthcare].[trg_AuditAppointment]
ON [Healthcare].[Appointment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action nvarchar(50);
    DECLARE @Details nvarchar(1000);
    DECLARE @RecordId int;

    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        IF EXISTS (SELECT * FROM deleted)
        BEGIN
            SET @Action = 'UPDATE';
            SELECT TOP 1 @RecordId = Id FROM inserted;
            SET @Details = 'Updated Appointment for PatientId: ' + CAST((SELECT PatientId FROM inserted) AS NVARCHAR(50));
        END
        ELSE
        BEGIN
            SET @Action = 'INSERT';
            SELECT TOP 1 @RecordId = Id FROM inserted;
            SET @Details = 'Created Appointment for PatientId: ' + CAST((SELECT PatientId FROM inserted) AS NVARCHAR(50));
        END
    END
    ELSE
    BEGIN
        SET @Action = 'DELETE';
        SELECT TOP 1 @RecordId = Id FROM deleted;
        SET @Details = 'Deleted Appointment Id: ' + CAST((SELECT Id FROM deleted) AS NVARCHAR(50));
    END

    INSERT INTO [Healthcare].[AuditLog] ([Action], [TableName], [RecordId], [Date], [Details])
    VALUES (@Action, 'Appointment', @RecordId, GETDATE(), @Details);
END
GO
