CREATE DATABASE HospitalManagementLab10DB;
GO
USE HospitalManagementLab10DB;
GO
CREATE TABLE dbo.patients
(
 Id INT IDENTITY(1,1) PRIMARY KEY,
 PatientName NVARCHAR(100) NOT NULL,
 PatientNumber NVARCHAR(30) NOT NULL,
 DoctorName NVARCHAR(100) NOT NULL,
 VisitDate DATE NOT NULL,
 TreatmentStatus NVARCHAR(30) NOT NULL CHECK (TreatmentStatus IN ('Admitted','Discharged','UnderTreatment'))
);
GO
