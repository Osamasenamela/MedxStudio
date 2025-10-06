-- Migration: Add Medical Aid Integration Tables
-- Date: 2024-01-01
-- Description: Adds tables for medical aid eligibility checking, consent logging, and analytics

-- Create EligibilityChecks table
CREATE TABLE [dbo].[EligibilityChecks] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [PatientId] int NOT NULL,
    [SchemeCode] nvarchar(50) NOT NULL,
    [MembershipHash] nvarchar(128) NOT NULL,
    [Result] nvarchar(20) NOT NULL,
    [Details] nvarchar(max) NULL,
    [VendorTransactionId] nvarchar(100) NULL,
    [CheckedByUserId] int NOT NULL,
    [CheckedAt] datetimeoffset(7) NOT NULL,
    CONSTRAINT [PK_EligibilityChecks] PRIMARY KEY ([Id])
);

-- Create ConsentLogs table
CREATE TABLE [dbo].[ConsentLogs] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [PatientId] int NOT NULL,
    [ConsentType] nvarchar(50) NOT NULL,
    [ConsentTextVersion] nvarchar(max) NOT NULL,
    [GivenAt] datetimeoffset(7) NOT NULL,
    [GivenByUserId] int NOT NULL,
    [IPAddress] nvarchar(50) NULL,
    [UserAgent] nvarchar(500) NULL,
    CONSTRAINT [PK_ConsentLogs] PRIMARY KEY ([Id])
);

-- Create foreign key constraints
ALTER TABLE [dbo].[EligibilityChecks] 
ADD CONSTRAINT [FK_EligibilityChecks_Patients_PatientId] 
FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patients] ([PatientID]) ON DELETE CASCADE;

ALTER TABLE [dbo].[EligibilityChecks] 
ADD CONSTRAINT [FK_EligibilityChecks_Users_CheckedByUserId] 
FOREIGN KEY ([CheckedByUserId]) REFERENCES [dbo].[Users] ([UserID]) ON DELETE CASCADE;

ALTER TABLE [dbo].[ConsentLogs] 
ADD CONSTRAINT [FK_ConsentLogs_Patients_PatientId] 
FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patients] ([PatientID]) ON DELETE CASCADE;

ALTER TABLE [dbo].[ConsentLogs] 
ADD CONSTRAINT [FK_ConsentLogs_Users_GivenByUserId] 
FOREIGN KEY ([GivenByUserId]) REFERENCES [dbo].[Users] ([UserID]) ON DELETE CASCADE;

-- Create indexes for performance
CREATE INDEX [IX_EligibilityChecks_PatientId] ON [dbo].[EligibilityChecks] ([PatientId]);
CREATE INDEX [IX_EligibilityChecks_SchemeCode] ON [dbo].[EligibilityChecks] ([SchemeCode]);
CREATE INDEX [IX_EligibilityChecks_CheckedAt] ON [dbo].[EligibilityChecks] ([CheckedAt]);
CREATE INDEX [IX_EligibilityChecks_Result] ON [dbo].[EligibilityChecks] ([Result]);

CREATE INDEX [IX_ConsentLogs_PatientId] ON [dbo].[ConsentLogs] ([PatientId]);
CREATE INDEX [IX_ConsentLogs_ConsentType] ON [dbo].[ConsentLogs] ([ConsentType]);
CREATE INDEX [IX_ConsentLogs_GivenAt] ON [dbo].[ConsentLogs] ([GivenAt]);

-- Add constraints for data integrity
ALTER TABLE [dbo].[EligibilityChecks] 
ADD CONSTRAINT [CK_EligibilityChecks_Result] 
CHECK ([Result] IN ('Valid', 'Partial', 'Invalid', 'Error'));

ALTER TABLE [dbo].[ConsentLogs] 
ADD CONSTRAINT [CK_ConsentLogs_ConsentType] 
CHECK ([ConsentType] IN ('MedicalAidCheck', 'DataProcessing', 'Marketing', 'Research'));

-- Insert sample consent text versions
INSERT INTO [dbo].[ConsentTextVersions] ([Version], [ConsentType], [Text], [EffectiveDate])
VALUES 
('1.0', 'MedicalAidCheck', 'I consent to the practice checking my medical aid eligibility for treatment purposes. This includes verifying my membership status, benefits, and any co-payment requirements.', '2024-01-01'),
('1.0', 'DataProcessing', 'I consent to the processing of my personal and medical data for healthcare purposes, including treatment, billing, and medical aid claims.', '2024-01-01');

-- Create ConsentTextVersions table for versioning
CREATE TABLE [dbo].[ConsentTextVersions] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Version] nvarchar(10) NOT NULL,
    [ConsentType] nvarchar(50) NOT NULL,
    [Text] nvarchar(max) NOT NULL,
    [EffectiveDate] date NOT NULL,
    [IsActive] bit NOT NULL DEFAULT 1,
    CONSTRAINT [PK_ConsentTextVersions] PRIMARY KEY ([Id])
);

-- Add audit columns to existing tables (if not already present)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Patients') AND name = 'CreatedAt')
BEGIN
    ALTER TABLE [dbo].[Patients] ADD [CreatedAt] datetimeoffset(7) NOT NULL DEFAULT GETUTCDATE();
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Patients') AND name = 'UpdatedAt')
BEGIN
    ALTER TABLE [dbo].[Patients] ADD [UpdatedAt] datetimeoffset(7) NULL;
END

-- Create stored procedure for analytics
CREATE PROCEDURE [dbo].[sp_GetEligibilityAnalytics]
    @StartDate datetimeoffset = NULL,
    @EndDate datetimeoffset = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(month, -1, GETUTCDATE());
    IF @EndDate IS NULL SET @EndDate = GETUTCDATE();
    
    SELECT 
        COUNT(*) as TotalChecks,
        SUM(CASE WHEN Result IN ('Valid', 'Partial') THEN 1 ELSE 0 END) as SuccessfulChecks,
        AVG(CASE WHEN Result IN ('Valid', 'Partial') THEN 1.0 ELSE 0.0 END) * 100 as SuccessRate,
        COUNT(DISTINCT PatientId) as UniquePatients,
        COUNT(DISTINCT SchemeCode) as SchemesUsed
    FROM EligibilityChecks 
    WHERE CheckedAt BETWEEN @StartDate AND @EndDate;
    
    SELECT 
        SchemeCode,
        COUNT(*) as CheckCount,
        SUM(CASE WHEN Result IN ('Valid', 'Partial') THEN 1 ELSE 0 END) as SuccessCount,
        AVG(CASE WHEN Result IN ('Valid', 'Partial') THEN 1.0 ELSE 0.0 END) * 100 as SuccessRate
    FROM EligibilityChecks 
    WHERE CheckedAt BETWEEN @StartDate AND @EndDate
    GROUP BY SchemeCode
    ORDER BY CheckCount DESC;
END;

-- Create view for dashboard analytics
CREATE VIEW [dbo].[vw_EligibilityDashboard] AS
SELECT 
    CAST(CheckedAt AS DATE) as CheckDate,
    COUNT(*) as TotalChecks,
    SUM(CASE WHEN Result = 'Valid' THEN 1 ELSE 0 END) as ValidChecks,
    SUM(CASE WHEN Result = 'Partial' THEN 1 ELSE 0 END) as PartialChecks,
    SUM(CASE WHEN Result = 'Invalid' THEN 1 ELSE 0 END) as InvalidChecks,
    SUM(CASE WHEN Result = 'Error' THEN 1 ELSE 0 END) as ErrorChecks,
    AVG(CASE WHEN Result IN ('Valid', 'Partial') THEN 1.0 ELSE 0.0 END) * 100 as SuccessRate
FROM EligibilityChecks
GROUP BY CAST(CheckedAt AS DATE);

-- Grant permissions (adjust as needed for your security model)
-- GRANT SELECT, INSERT, UPDATE ON EligibilityChecks TO [YourAppRole];
-- GRANT SELECT, INSERT, UPDATE ON ConsentLogs TO [YourAppRole];
-- GRANT EXECUTE ON sp_GetEligibilityAnalytics TO [YourAppRole];
