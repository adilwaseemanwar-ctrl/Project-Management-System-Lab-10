LAB 10 - HOSPITAL MANAGEMENT SYSTEM (WEB API)

This project uses ASP.NET Core Web API, Entity Framework Core, SQL Server and Swagger.

API ENDPOINTS
GET     /api/patients       Get all patient records
GET     /api/patients/{id}  Get one patient record
POST    /api/patients       Add a patient
PUT     /api/patients/{id}  Update a patient
DELETE  /api/patients/{id}  Delete a patient

PATIENT FIELDS
Id, PatientName, PatientNumber, DoctorName, VisitDate, TreatmentStatus
TreatmentStatus values: Admitted, Discharged, UnderTreatment

DATABASE
1. Run Database/HospitalManagementLab10DB.sql in SQL Server Management Studio.
2. Connection string is in appsettings.json.
3. Update DefaultConnection if your LocalDB instance differs.

RUN
1. Open Hospital_Management_System_Lab10_API.csproj in Visual Studio.
2. Restore NuGet packages and run the project.
3. Open /swagger at the launched application URL.

POST / PUT JSON EXAMPLE
{
  "patientName": "Ahmed Ali",
  "patientNumber": "P-001",
  "doctorName": "Dr. Ahmed",
  "visitDate": "2026-12-01",
  "treatmentStatus": "Admitted"
}

GitHub repository link: [PASTE YOUR GITHUB REPOSITORY LINK HERE]
