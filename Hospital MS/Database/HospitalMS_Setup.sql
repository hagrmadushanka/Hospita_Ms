CREATE DATABASE HospitalMS;
GO

USE HospitalMS;
GO

-- Create Doctor and Patient tables here.

-- Doctor Table --
CREATE TABLE [dbo].[Doctor] (
    [DocId]      INT          NOT NULL,
    [DocName]    VARCHAR (50) NOT NULL,
    [DocGen]     VARCHAR (50) NOT NULL,
    [Experience] VARCHAR (50) NOT NULL,
    [Licensce]   VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([DocId] ASC)
);


-- Patient Table --
CREATE TABLE [dbo].[Patient] (
    [PId]          INT          NOT NULL,
    [PName]        VARCHAR (50) NOT NULL,
    [PAddress]     VARCHAR (50) NOT NULL,
    [PAge]         INT          NOT NULL,
    [PPhone]       VARCHAR (50) NOT NULL,
    [PGen]         VARCHAR (50) NOT NULL,
    [BloodGroup]   VARCHAR (50) NOT NULL,
    [MajorDisease] VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([PId] ASC)
);


-- Diagnosis Table --

CREATE TABLE [dbo].[Diagnosis ] (
    [DId]            INT          NOT NULL,
    [PatientId]      INT          NOT NULL,
    [PatientName]    VARCHAR (50) NOT NULL,
    [Symptoms]       VARCHAR (50) NOT NULL,
    [DiagnosticTest] VARCHAR (50) NOT NULL,
    [Medicines]      VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([DId] ASC),
    CONSTRAINT [FK1] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patient] ([PId])
);




