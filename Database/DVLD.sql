/*
    DVLD - Driving & Vehicle License Department
    Creates the DVLD database: tables, views, functions, stored procedures and the starting data
    (countries, application types, license classes and test types).

    Before you run it: write a password for the first user in @AdminPassword (end of part 2).
*/
IF DB_ID('DVLD') IS NULL
    CREATE DATABASE DVLD;
GO
USE DVLD;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Stop if the database already has its tables.
IF OBJECT_ID('dbo.People', 'U') IS NOT NULL
BEGIN
    RAISERROR ('The DVLD database already has its tables.', 16, 1);
    SET NOEXEC ON;
END;
GO

/* =========================================================
   1) TABLES
   ========================================================= */

CREATE TABLE dbo.Countries
(
    CountryID INT IDENTITY(1, 1) NOT NULL,
    CountryName NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Countries PRIMARY KEY (CountryID)
);
GO

CREATE TABLE dbo.People
(
    PersonID INT IDENTITY(1, 1) NOT NULL,
    NationalNo NVARCHAR(20) NOT NULL,
    FirstName NVARCHAR(20) NOT NULL,
    SecondName NVARCHAR(20) NOT NULL,
    ThirdName NVARCHAR(20) NULL,
    LastName NVARCHAR(20) NOT NULL,
    DateOfBirth DATETIME NOT NULL,
    Gendor TINYINT NOT NULL CONSTRAINT DF_People_Gendor DEFAULT ((0)),
    Address NVARCHAR(500) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(50) NULL,
    NationalityCountryID INT NOT NULL,
    ImagePath NVARCHAR(250) NULL,
    CONSTRAINT PK_People PRIMARY KEY (PersonID),
    CONSTRAINT UQ_People_NationalNo UNIQUE (NationalNo)
);
GO

CREATE TABLE dbo.Users
(
    UserID INT IDENTITY(1, 1) NOT NULL,
    PersonID INT NOT NULL,
    UserName NVARCHAR(20) NOT NULL,
    Password NVARCHAR(64) NOT NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserID)
);
GO

CREATE TABLE dbo.ApplicationTypes
(
    ApplicationTypeID INT IDENTITY(1, 1) NOT NULL,
    ApplicationTypeTitle NVARCHAR(150) NOT NULL,
    ApplicationFees SMALLMONEY NOT NULL CONSTRAINT DF_ApplicationTypes_Fees DEFAULT ((0)),
    ValidityLength TINYINT NULL,
    CONSTRAINT PK_ApplicationTypes PRIMARY KEY (ApplicationTypeID)
);
GO

CREATE TABLE dbo.Applications
(
    ApplicationID INT IDENTITY(1, 1) NOT NULL,
    ApplicantPersonID INT NOT NULL,
    ApplicationDate DATETIME NOT NULL,
    ApplicationTypeID INT NOT NULL,
    ApplicationStatus TINYINT NOT NULL CONSTRAINT DF_Applications_ApplicationStatus DEFAULT ((1)),
    LastStatusDate DATETIME NOT NULL,
    PaidFees SMALLMONEY NOT NULL,
    CreatedByUserID INT NOT NULL,
    CONSTRAINT PK_Applications PRIMARY KEY (ApplicationID)
);
GO

CREATE TABLE dbo.LicenseClasses
(
    LicenseClassID INT IDENTITY(1, 1) NOT NULL,
    ClassName NVARCHAR(50) NOT NULL,
    ClassDescription NVARCHAR(500) NOT NULL,
    MinimumAllowedAge TINYINT NOT NULL CONSTRAINT DF_LicenseClasses_Age DEFAULT ((18)),
    DefaultValidityLength TINYINT NOT NULL CONSTRAINT DF_LicenseClasses_DefaultPeriodLength DEFAULT ((1)),
    ClassFees SMALLMONEY NOT NULL CONSTRAINT DF_LicenseClasses_ClassFees DEFAULT ((0)),
    CONSTRAINT PK_LicenseClasses PRIMARY KEY (LicenseClassID)
);
GO

CREATE TABLE dbo.LocalDrivingLicenseApplications
(
    LocalDrivingLicenseApplicationID INT IDENTITY(1, 1) NOT NULL,
    ApplicationID INT NOT NULL,
    LicenseClassID INT NOT NULL,
    CONSTRAINT PK_DrivingLicsenseApplications PRIMARY KEY (LocalDrivingLicenseApplicationID)
);
GO

CREATE TABLE dbo.TestTypes
(
    TestTypeID INT IDENTITY(1, 1) NOT NULL,
    TestTypeTitle NVARCHAR(100) NOT NULL,
    TestTypeDescription NVARCHAR(500) NOT NULL,
    TestTypeFees SMALLMONEY NOT NULL,
    CONSTRAINT PK_TestTypes PRIMARY KEY (TestTypeID)
);
GO

CREATE TABLE dbo.TestAppointments
(
    TestAppointmentID INT IDENTITY(1, 1) NOT NULL,
    TestTypeID INT NOT NULL,
    LocalDrivingLicenseApplicationID INT NOT NULL,
    AppointmentDate SMALLDATETIME NOT NULL,
    PaidFees SMALLMONEY NOT NULL,
    CreatedByUserID INT NOT NULL,
    IsLocked BIT NOT NULL CONSTRAINT DF_TestAppointments_AppointmentLocked DEFAULT ((0)),
    RetakeTestApplicationID INT NULL,
    CONSTRAINT PK_TestAppointments PRIMARY KEY (TestAppointmentID)
);
GO

CREATE TABLE dbo.Tests
(
    TestID INT IDENTITY(1, 1) NOT NULL,
    TestAppointmentID INT NOT NULL,
    TestResult BIT NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedByUserID INT NOT NULL,
    Grade TINYINT NULL,
    CONSTRAINT PK_Tests PRIMARY KEY (TestID)
);
GO

CREATE TABLE dbo.Drivers
(
    DriverID INT IDENTITY(1, 1) NOT NULL,
    PersonID INT NOT NULL,
    CreatedByUserID INT NOT NULL,
    CreatedDate SMALLDATETIME NOT NULL,
    CONSTRAINT PK_Drivers_1 PRIMARY KEY (DriverID)
);
GO

CREATE TABLE dbo.Licenses
(
    LicenseID INT IDENTITY(1, 1) NOT NULL,
    ApplicationID INT NOT NULL,
    DriverID INT NOT NULL,
    LicenseClass INT NOT NULL,
    IssueDate DATETIME NOT NULL,
    ExpirationDate DATETIME NOT NULL,
    Notes NVARCHAR(500) NULL,
    PaidFees SMALLMONEY NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Licenses_IsActive DEFAULT ((1)),
    IssueReason TINYINT NOT NULL CONSTRAINT DF_Licenses_IssueReason DEFAULT ((1)),
    CreatedByUserID INT NOT NULL,
    CONSTRAINT PK_Licenses PRIMARY KEY (LicenseID)
);
GO

CREATE TABLE dbo.DetainedLicenses
(
    DetainID INT IDENTITY(1, 1) NOT NULL,
    LicenseID INT NOT NULL,
    DetainDate SMALLDATETIME NOT NULL,
    FineFees SMALLMONEY NOT NULL,
    CreatedByUserID INT NOT NULL,
    IsReleased BIT NOT NULL CONSTRAINT DF_DetainedLicenses_IsReleased DEFAULT ((0)),
    ReleaseDate SMALLDATETIME NULL,
    ReleasedByUserID INT NULL,
    ReleaseApplicationID INT NULL,
    DetainReason NVARCHAR(500) NOT NULL CONSTRAINT DF_DetainedLicenses_DetainReason DEFAULT (N''),
    CONSTRAINT PK_DetainedLicenses PRIMARY KEY (DetainID)
);
GO

CREATE TABLE dbo.InternationalLicenses
(
    InternationalLicenseID INT IDENTITY(1, 1) NOT NULL,
    ApplicationID INT NOT NULL,
    DriverID INT NOT NULL,
    IssuedUsingLocalLicenseID INT NOT NULL,
    IssueDate SMALLDATETIME NOT NULL,
    ExpirationDate SMALLDATETIME NOT NULL,
    IsActive BIT NOT NULL,
    CreatedByUserID INT NOT NULL,
    CONSTRAINT PK_InternationalLicenses PRIMARY KEY (InternationalLicenseID)
);
GO

-- The relations between the tables.
ALTER TABLE dbo.Applications ADD CONSTRAINT FK_Applications_ApplicationTypes FOREIGN KEY (ApplicationTypeID) REFERENCES dbo.ApplicationTypes (ApplicationTypeID);
ALTER TABLE dbo.Applications ADD CONSTRAINT FK_Applications_People FOREIGN KEY (ApplicantPersonID) REFERENCES dbo.People (PersonID);
ALTER TABLE dbo.Applications ADD CONSTRAINT FK_Applications_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.DetainedLicenses ADD CONSTRAINT FK_DetainedLicenses_Applications FOREIGN KEY (ReleaseApplicationID) REFERENCES dbo.Applications (ApplicationID);
ALTER TABLE dbo.DetainedLicenses ADD CONSTRAINT FK_DetainedLicenses_Licenses FOREIGN KEY (LicenseID) REFERENCES dbo.Licenses (LicenseID);
ALTER TABLE dbo.DetainedLicenses ADD CONSTRAINT FK_DetainedLicenses_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.DetainedLicenses ADD CONSTRAINT FK_DetainedLicenses_Users1 FOREIGN KEY (ReleasedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.Drivers ADD CONSTRAINT FK_Drivers_People FOREIGN KEY (PersonID) REFERENCES dbo.People (PersonID);
ALTER TABLE dbo.Drivers ADD CONSTRAINT FK_Drivers_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.InternationalLicenses ADD CONSTRAINT FK_InternationalLicenses_Applications FOREIGN KEY (ApplicationID) REFERENCES dbo.Applications (ApplicationID);
ALTER TABLE dbo.InternationalLicenses ADD CONSTRAINT FK_InternationalLicenses_Drivers FOREIGN KEY (DriverID) REFERENCES dbo.Drivers (DriverID);
ALTER TABLE dbo.InternationalLicenses ADD CONSTRAINT FK_InternationalLicenses_Licenses FOREIGN KEY (IssuedUsingLocalLicenseID) REFERENCES dbo.Licenses (LicenseID);
ALTER TABLE dbo.InternationalLicenses ADD CONSTRAINT FK_InternationalLicenses_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.Licenses ADD CONSTRAINT FK_Licenses_Applications FOREIGN KEY (ApplicationID) REFERENCES dbo.Applications (ApplicationID);
ALTER TABLE dbo.Licenses ADD CONSTRAINT FK_Licenses_Drivers FOREIGN KEY (DriverID) REFERENCES dbo.Drivers (DriverID);
ALTER TABLE dbo.Licenses ADD CONSTRAINT FK_Licenses_LicenseClasses FOREIGN KEY (LicenseClass) REFERENCES dbo.LicenseClasses (LicenseClassID);
ALTER TABLE dbo.Licenses ADD CONSTRAINT FK_Licenses_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.LocalDrivingLicenseApplications ADD CONSTRAINT FK_DrivingLicsenseApplications_Applications FOREIGN KEY (ApplicationID) REFERENCES dbo.Applications (ApplicationID);
ALTER TABLE dbo.LocalDrivingLicenseApplications ADD CONSTRAINT FK_DrivingLicsenseApplications_LicenseClasses FOREIGN KEY (LicenseClassID) REFERENCES dbo.LicenseClasses (LicenseClassID);
ALTER TABLE dbo.People ADD CONSTRAINT FK_People_Countries1 FOREIGN KEY (NationalityCountryID) REFERENCES dbo.Countries (CountryID);
ALTER TABLE dbo.TestAppointments ADD CONSTRAINT FK_TestAppointments_Applications FOREIGN KEY (RetakeTestApplicationID) REFERENCES dbo.Applications (ApplicationID);
ALTER TABLE dbo.TestAppointments ADD CONSTRAINT FK_TestAppointments_LocalDrivingLicenseApplications FOREIGN KEY (LocalDrivingLicenseApplicationID) REFERENCES dbo.LocalDrivingLicenseApplications (LocalDrivingLicenseApplicationID);
ALTER TABLE dbo.TestAppointments ADD CONSTRAINT FK_TestAppointments_TestTypes FOREIGN KEY (TestTypeID) REFERENCES dbo.TestTypes (TestTypeID);
ALTER TABLE dbo.TestAppointments ADD CONSTRAINT FK_TestAppointments_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.Tests ADD CONSTRAINT FK_Tests_TestAppointments FOREIGN KEY (TestAppointmentID) REFERENCES dbo.TestAppointments (TestAppointmentID);
ALTER TABLE dbo.Tests ADD CONSTRAINT FK_Tests_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID);
ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_People FOREIGN KEY (PersonID) REFERENCES dbo.People (PersonID);
GO

/* =========================================================
   2) STARTING DATA
   ========================================================= */

SET IDENTITY_INSERT dbo.Countries ON;
INSERT INTO dbo.Countries (CountryID, CountryName) VALUES
    (1, N'Afghanistan'),
    (2, N'Albania'),
    (3, N'Algeria'),
    (4, N'Andorra'),
    (5, N'Angola'),
    (6, N'Antigua and Barbuda'),
    (7, N'Argentina'),
    (8, N'Armenia'),
    (9, N'Austria'),
    (10, N'Azerbaijan'),
    (11, N'Bahrain'),
    (12, N'Bangladesh'),
    (13, N'Barbados'),
    (14, N'Belarus'),
    (15, N'Belgium'),
    (16, N'Belize'),
    (17, N'Benin'),
    (18, N'Bhutan'),
    (19, N'Bolivia'),
    (20, N'Bosnia and Herzegovina'),
    (21, N'Botswana'),
    (22, N'Brazil'),
    (23, N'Brunei'),
    (24, N'Bulgaria'),
    (25, N'Burkina Faso'),
    (26, N'Burundi'),
    (27, N'Cabo Verde'),
    (28, N'Cambodia'),
    (29, N'Cameroon'),
    (30, N'Canada'),
    (31, N'Central African Republic'),
    (32, N'Chad'),
    (33, N'Channel Islands'),
    (34, N'Chile'),
    (35, N'China'),
    (36, N'Colombia'),
    (37, N'Comoros'),
    (38, N'Congo'),
    (39, N'Costa Rica'),
    (40, N'Côte d''Ivoire'),
    (41, N'Croatia'),
    (42, N'Cuba'),
    (43, N'Cyprus'),
    (44, N'Czech Republic'),
    (45, N'Denmark'),
    (46, N'Djibouti'),
    (47, N'Dominica'),
    (48, N'Dominican Republic'),
    (49, N'DR Congo'),
    (50, N'Ecuador'),
    (51, N'Egypt'),
    (52, N'El Salvador'),
    (53, N'Equatorial Guinea'),
    (54, N'Eritrea'),
    (55, N'Estonia'),
    (56, N'Eswatini'),
    (57, N'Ethiopia'),
    (58, N'Faeroe Islands'),
    (59, N'Finland'),
    (60, N'France'),
    (61, N'French Guiana'),
    (62, N'Gabon'),
    (63, N'Gambia'),
    (64, N'Georgia'),
    (65, N'Germany'),
    (66, N'Ghana'),
    (67, N'Gibraltar'),
    (68, N'Greece'),
    (69, N'Grenada'),
    (70, N'Guatemala'),
    (71, N'Guinea'),
    (72, N'Guinea-Bissau'),
    (73, N'Guyana'),
    (74, N'Haiti'),
    (75, N'Holy See'),
    (76, N'Honduras'),
    (77, N'Hong Kong'),
    (78, N'Hungary'),
    (79, N'Iceland'),
    (80, N'India'),
    (81, N'Indonesia'),
    (82, N'Iran'),
    (83, N'Iraq'),
    (84, N'Ireland'),
    (85, N'Isle of Man'),
    (86, N'Israel'),
    (87, N'Italy'),
    (88, N'Jamaica'),
    (89, N'Japan'),
    (90, N'Jordan'),
    (91, N'Kazakhstan'),
    (92, N'Kenya'),
    (93, N'Kuwait'),
    (94, N'Kyrgyzstan'),
    (95, N'Laos'),
    (96, N'Latvia'),
    (97, N'Lebanon'),
    (98, N'Lesotho'),
    (99, N'Liberia'),
    (100, N'Libya'),
    (101, N'Liechtenstein'),
    (102, N'Lithuania'),
    (103, N'Luxembourg'),
    (104, N'Macao'),
    (105, N'Madagascar'),
    (106, N'Malawi'),
    (107, N'Malaysia'),
    (108, N'Maldives'),
    (109, N'Mali'),
    (110, N'Malta'),
    (111, N'Mauritania'),
    (112, N'Mauritius'),
    (113, N'Mayotte'),
    (114, N'Mexico'),
    (115, N'Moldova'),
    (116, N'Monaco'),
    (117, N'Mongolia'),
    (118, N'Montenegro'),
    (119, N'Morocco'),
    (120, N'Mozambique'),
    (121, N'Myanmar'),
    (122, N'Namibia'),
    (123, N'Nepal'),
    (124, N'Netherlands'),
    (125, N'Nicaragua'),
    (126, N'Niger'),
    (127, N'Nigeria'),
    (128, N'North Korea'),
    (129, N'North Macedonia'),
    (130, N'Norway'),
    (131, N'Oman'),
    (132, N'Pakistan'),
    (133, N'Panama'),
    (134, N'Paraguay'),
    (135, N'Peru'),
    (136, N'Philippines'),
    (137, N'Poland'),
    (138, N'Portugal'),
    (139, N'Qatar'),
    (140, N'Réunion'),
    (141, N'Romania'),
    (142, N'Russia'),
    (143, N'Rwanda'),
    (144, N'Saint Helena'),
    (145, N'Saint Kitts and Nevis'),
    (146, N'Saint Lucia'),
    (147, N'Saint Vincent and the Grenadines'),
    (148, N'San Marino'),
    (149, N'Sao Tome & Principe'),
    (150, N'Saudi Arabia'),
    (151, N'Senegal'),
    (152, N'Serbia'),
    (153, N'Seychelles'),
    (154, N'Sierra Leone'),
    (155, N'Singapore'),
    (156, N'Slovakia'),
    (157, N'Slovenia'),
    (158, N'Somalia'),
    (159, N'South Africa'),
    (160, N'South Korea'),
    (161, N'South Sudan'),
    (162, N'Spain'),
    (163, N'Sri Lanka'),
    (164, N'State of Palestine'),
    (165, N'Sudan'),
    (166, N'Suriname'),
    (167, N'Sweden'),
    (168, N'Switzerland'),
    (169, N'Syria'),
    (170, N'Taiwan'),
    (171, N'Tajikistan'),
    (172, N'Tanzania'),
    (173, N'Thailand'),
    (174, N'The Bahamas'),
    (175, N'Timor-Leste'),
    (176, N'Togo'),
    (177, N'Trinidad and Tobago'),
    (178, N'Tunisia'),
    (179, N'Turkey'),
    (180, N'Turkmenistan'),
    (181, N'Uganda'),
    (182, N'Ukraine'),
    (183, N'United Arab Emirates'),
    (184, N'United Kingdom'),
    (185, N'United States'),
    (186, N'Uruguay'),
    (187, N'Uzbekistan'),
    (188, N'Venezuela'),
    (189, N'Vietnam'),
    (190, N'Western Sahara'),
    (191, N'Yemen'),
    (192, N'Zambia'),
    (193, N'Zimbabwe');
SET IDENTITY_INSERT dbo.Countries OFF;
GO

SET IDENTITY_INSERT dbo.ApplicationTypes ON;
INSERT INTO dbo.ApplicationTypes (ApplicationTypeID, ApplicationTypeTitle, ApplicationFees, ValidityLength) VALUES
    (1, N'New Local Driving License Service', 5.0000, NULL),
    (2, N'Renew Driving License Service', 10.0000, NULL),
    (3, N'Replacement for a Lost Driving License', 20.0000, NULL),
    (4, N'Replacement for a Damaged Driving License', 20.0000, NULL),
    (5, N'Release Detained Driving License', 5.0000, NULL),
    (6, N'New International License', 20.0000, 1),
    (7, N'Retake Test', 5.0000, NULL);
SET IDENTITY_INSERT dbo.ApplicationTypes OFF;
GO

SET IDENTITY_INSERT dbo.LicenseClasses ON;
INSERT INTO dbo.LicenseClasses (LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees) VALUES
    (1, N'Class 1 - Small Motorcycle', N'It allows the driver to drive small motorcycles, It is suitable for motorcycles with small capacity and limited power.', 18, 5, 15.0000),
    (2, N'Class 2 - Heavy Motorcycle License', N'Heavy Motorcycle License (Large Motorcycle License)', 21, 5, 30.0000),
    (3, N'Class 3 - Ordinary driving license', N'Ordinary driving license (car licence)', 18, 10, 20.0000),
    (4, N'Class 4 - Commercial', N'Commercial driving license (taxi/limousine)', 21, 10, 200.0000),
    (5, N'Class 5 - Agricultural', N'Agricultural and work vehicles used in farming or construction, (tractors / tillage machinery)', 21, 10, 50.0000),
    (6, N'Class 6 - Small and medium bus', N'Small and medium bus license', 21, 10, 250.0000),
    (7, N'Class 7 - Truck and heavy vehicle', N'Truck and heavy vehicle license', 21, 10, 300.0000);
SET IDENTITY_INSERT dbo.LicenseClasses OFF;
GO

SET IDENTITY_INSERT dbo.TestTypes ON;
INSERT INTO dbo.TestTypes (TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees) VALUES
    (1, N'Vision Test', N'This assesses the applicant''s visual acuity to ensure they have sufficient vision to drive safely.', 10.0000),
    (2, N'Written (Theory) Test', N'This test assesses the applicant''s knowledge of traffic rules, road signs, and driving regulations. It typically consists of multiple-choice questions, and the applicant must select the correct answer(s). The written test aims to ensure that the applicant understands the rules of the road and can apply them in various driving scenarios.', 20.0000),
    (3, N'Practical (Street) Test', N'This test evaluates the applicant''s driving skills and ability to operate a motor vehicle safely on public roads. A licensed examiner accompanies the applicant in the vehicle and observes their driving performance.', 30.0000);
SET IDENTITY_INSERT dbo.TestTypes OFF;
GO

-- The first user of the system. Write a password for it here before you run the script.
DECLARE @AdminPassword NVARCHAR(50) = N'WRITE_A_PASSWORD_HERE';

INSERT INTO dbo.People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, [Address], Phone, Email, NationalityCountryID, ImagePath)
VALUES (N'A1', N'System', N'Admin', NULL, N'User', '1990-01-01', 0, N'Amman', N'0790000000', NULL,
        (SELECT CountryID FROM dbo.Countries WHERE CountryName = N'Jordan'), NULL);

INSERT INTO dbo.Users (PersonID, UserName, [Password], IsActive)
VALUES (SCOPE_IDENTITY(), N'admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', @AdminPassword), 2), 1);
GO

/* =========================================================
   3) VIEWS, FUNCTIONS AND STORED PROCEDURES
   ========================================================= */

/* =========================================================
   3) VIEWS AND FUNCTIONS
   ========================================================= */

CREATE   VIEW dbo.People_View
AS
    SELECT
        PersonID,
        NationalNo,
        CONCAT(FirstName, ' ', SecondName, ' ', ISNULL(ThirdName + ' ', ''), LastName) AS FullName
    FROM dbo.People;
GO

CREATE FUNCTION dbo.fn_ApplicationStatusName (@ApplicationStatus TINYINT)
RETURNS NVARCHAR(20)
AS
BEGIN
    RETURN CASE @ApplicationStatus WHEN 1 THEN N'New' WHEN 2 THEN N'Cancelled' WHEN 3 THEN N'Completed' ELSE N'Unknown' END;
END;
GO

CREATE FUNCTION dbo.fn_HasPassedTest (@LocalDrivingLicenseApplicationID INT, @TestTypeID INT)
RETURNS BIT
AS
BEGIN
    RETURN CASE WHEN EXISTS
    (
        SELECT 1
        FROM dbo.TestAppointments AS A
        INNER JOIN dbo.Tests AS T ON T.TestAppointmentID = A.TestAppointmentID
        WHERE A.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
          AND A.TestTypeID = @TestTypeID
          AND T.TestResult = 1
    ) THEN 1 ELSE 0 END;
END;
GO

CREATE FUNCTION dbo.fn_IsLicenseDetained (@LicenseID INT)
RETURNS BIT
AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1 FROM dbo.DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0)
        THEN 1 ELSE 0 END;
END;
GO

CREATE FUNCTION dbo.fn_IssueReasonName (@IssueReason TINYINT)
RETURNS NVARCHAR(30)
AS
BEGIN
    RETURN CASE @IssueReason
        WHEN 1 THEN N'First Time'
        WHEN 2 THEN N'Renew'
        WHEN 3 THEN N'Replacement for Damaged'
        WHEN 4 THEN N'Replacement for Lost'
        ELSE N'Unknown'
    END;
END;
GO

CREATE FUNCTION dbo.fn_PassedTestCount (@LocalDrivingLicenseApplicationID INT)
RETURNS INT
AS
BEGIN
    RETURN
    (
        SELECT COUNT(DISTINCT A.TestTypeID)
        FROM dbo.TestAppointments AS A
        INNER JOIN dbo.Tests AS T ON T.TestAppointmentID = A.TestAppointmentID
        WHERE A.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
          AND T.TestResult = 1
    );
END;
GO

-- A renewal needs the vision test only, a new license needs the three tests.
CREATE   FUNCTION dbo.fn_RequiredTestCount (@ApplicationTypeID INT)
RETURNS INT
AS
BEGIN
    RETURN CASE @ApplicationTypeID WHEN 2 THEN 1 ELSE 3 END;
END;
GO

-- Number of tests of this type already taken before the appointment (passed or failed).
CREATE   FUNCTION dbo.fn_TestTrialCount (@LocalDrivingLicenseApplicationID INT, @TestTypeID INT, @BeforeAppointmentID INT)
RETURNS INT
AS
BEGIN
    RETURN
    (
        SELECT COUNT(*)
        FROM dbo.TestAppointments AS A
        INNER JOIN dbo.Tests AS T ON T.TestAppointmentID = A.TestAppointmentID
        WHERE A.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
          AND A.TestTypeID = @TestTypeID
          AND (@BeforeAppointmentID IS NULL OR A.TestAppointmentID < @BeforeAppointmentID)
    );
END;
GO

-- The rules of a new or edited local license application. Returns NULL when they are met.
CREATE   FUNCTION dbo.fn_ValidateLocalApplication
(
    @ApplicantPersonID INT,
    @LicenseClassID INT,
    @LocalDrivingLicenseApplicationID INT
)
RETURNS NVARCHAR(500)
AS
BEGIN
    DECLARE @DateOfBirth DATE = (SELECT DateOfBirth FROM dbo.People WHERE PersonID = @ApplicantPersonID);
    DECLARE @MinimumAllowedAge TINYINT = (SELECT MinimumAllowedAge FROM dbo.LicenseClasses WHERE LicenseClassID = @LicenseClassID);

    RETURN CASE
        WHEN DATEADD(YEAR, @MinimumAllowedAge, @DateOfBirth) > CAST(GETDATE() AS DATE)
            THEN CONCAT('The applicant must be at least ', @MinimumAllowedAge, ' years old for this license class.')
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.Licenses AS I
            INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
            WHERE D.PersonID = @ApplicantPersonID AND I.LicenseClass = @LicenseClassID
        )
            THEN 'This person already has a license of this class.'
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.Applications AS A
            INNER JOIN dbo.LocalDrivingLicenseApplications AS L ON L.ApplicationID = A.ApplicationID
            WHERE A.ApplicantPersonID = @ApplicantPersonID
              AND L.LicenseClassID = @LicenseClassID
              AND A.ApplicationStatus = 1
              AND L.LocalDrivingLicenseApplicationID <> @LocalDrivingLicenseApplicationID
        )
            THEN 'This person already has a New application for this license class.'
    END;
END;
GO

-- Two rows are saved (the application and the local application), so they are in one transaction.
CREATE   PROCEDURE dbo.sp_AddNewLocalDrivingLicenseApplication
    @ApplicantPersonID INT,
    @LicenseClassID INT,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @OutputMessage = ISNULL(dbo.fn_ValidateLocalApplication(@ApplicantPersonID, @LicenseClassID, 0), 'Success');

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Applications
        (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    SELECT @ApplicantPersonID, GETDATE(), ApplicationTypeID, 1, GETDATE(), ApplicationFees, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = 1;

    INSERT INTO dbo.LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
    VALUES (SCOPE_IDENTITY(), @LicenseClassID);

    DECLARE @LocalDrivingLicenseApplicationID INT = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    SELECT @LocalDrivingLicenseApplicationID;
END;
GO

/* =========================================================
   1) PEOPLE
   ========================================================= */

CREATE   PROCEDURE dbo.sp_AddNewPerson
    @NationalNo NVARCHAR(20),
    @FirstName NVARCHAR(20),
    @SecondName NVARCHAR(20),
    @ThirdName NVARCHAR(20),
    @LastName NVARCHAR(20),
    @DateOfBirth DATETIME,
    @Gendor TINYINT,
    @Address NVARCHAR(500),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(50),
    @NationalityCountryID INT,
    @ImagePath NVARCHAR(250),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.People WHERE NationalNo = @NationalNo)
    BEGIN
        SET @OutputMessage = 'This National No is already used by another person.';
        RETURN;
    END;

    INSERT INTO dbo.People
        (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor,
         [Address], Phone, Email, NationalityCountryID, ImagePath)
    VALUES
        (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor,
         @Address, @Phone, @Email, @NationalityCountryID, @ImagePath);

    SET @OutputMessage = 'Success';
    SELECT SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE dbo.sp_AddNewUser
    @PersonID INT,
    @UserName NVARCHAR(20),
    @Password NVARCHAR(64),
    @IsActive BIT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN EXISTS (SELECT 1 FROM dbo.Users WHERE PersonID = @PersonID) THEN 'This person already has a user account.'
        WHEN EXISTS (SELECT 1 FROM dbo.Users WHERE UserName = @UserName) THEN 'This user name is already used.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    INSERT INTO dbo.Users (PersonID, UserName, [Password], IsActive)
    VALUES (@PersonID, @UserName, @Password, @IsActive);

    SELECT SCOPE_IDENTITY();
END;
GO

-- A renewal is a local application with the vision test only. The new license is issued after the test.
CREATE   PROCEDURE dbo.sp_AddRenewLicenseApplication
    @LicenseID INT,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @PersonID INT;
    DECLARE @LicenseClassID INT;
    DECLARE @IsActive BIT;
    DECLARE @ExpirationDate DATETIME;

    SELECT
        @PersonID = D.PersonID,
        @LicenseClassID = I.LicenseClass,
        @IsActive = I.IsActive,
        @ExpirationDate = I.ExpirationDate
    FROM dbo.Licenses AS I
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    WHERE I.LicenseID = @LicenseID;

    SET @OutputMessage = CASE
        WHEN @IsActive = 0 THEN 'This license is not active.'
        WHEN @ExpirationDate > GETDATE() THEN 'This license has not expired yet.'
        WHEN dbo.fn_IsLicenseDetained(@LicenseID) = 1 THEN 'This license is detained. Release it first.'
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.Applications AS A
            INNER JOIN dbo.LocalDrivingLicenseApplications AS L ON L.ApplicationID = A.ApplicationID
            WHERE A.ApplicantPersonID = @PersonID
              AND A.ApplicationTypeID = 2
              AND A.ApplicationStatus = 1
              AND L.LicenseClassID = @LicenseClassID
        )
            THEN 'This license already has a New renew application.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Applications
        (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    SELECT @PersonID, GETDATE(), ApplicationTypeID, 1, GETDATE(), ApplicationFees, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = 2;

    INSERT INTO dbo.LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
    VALUES (SCOPE_IDENTITY(), @LicenseClassID);

    DECLARE @LocalDrivingLicenseApplicationID INT = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    SELECT @LocalDrivingLicenseApplicationID;
END;
GO

-- The test result is saved and the appointment is locked, in one transaction.
CREATE   PROCEDURE dbo.sp_AddTest
    @TestAppointmentID INT,
    @TestResult BIT,
    @Grade TINYINT,
    @Notes NVARCHAR(500),
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TestTypeID INT;
    DECLARE @AppointmentDate DATE;
    DECLARE @IsLocked BIT;

    SELECT @TestTypeID = TestTypeID, @AppointmentDate = AppointmentDate, @IsLocked = IsLocked
    FROM dbo.TestAppointments
    WHERE TestAppointmentID = @TestAppointmentID;

    SET @OutputMessage = CASE
        WHEN @IsLocked = 1 THEN 'This test was already taken.'
        WHEN @AppointmentDate > CAST(GETDATE() AS DATE) THEN 'The test cannot be taken before its appointment date.'
        WHEN @TestTypeID = 2 AND (@Grade IS NULL OR @Grade > 100) THEN 'Enter the theory test grade (0 - 100).'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Tests (TestAppointmentID, TestResult, Grade, Notes, CreatedByUserID)
    VALUES (@TestAppointmentID, @TestResult, CASE WHEN @TestTypeID = 2 THEN @Grade END, @Notes, @CreatedByUserID);

    DECLARE @TestID INT = SCOPE_IDENTITY();

    UPDATE dbo.TestAppointments SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID;

    COMMIT TRANSACTION;

    SELECT @TestID;
END;
GO

/* =========================================================
   5) TESTS
   ========================================================= */

-- A failed test needs a new appointment with a paid Retake Test application.
CREATE   PROCEDURE dbo.sp_AddTestAppointment
    @LocalDrivingLicenseApplicationID INT,
    @TestTypeID INT,
    @AppointmentDate DATETIME,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ApplicantPersonID INT;
    DECLARE @ApplicationTypeID INT;
    DECLARE @ApplicationStatus TINYINT;

    SELECT
        @ApplicantPersonID = A.ApplicantPersonID,
        @ApplicationTypeID = A.ApplicationTypeID,
        @ApplicationStatus = A.ApplicationStatus
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;

    SET @OutputMessage = CASE
        WHEN @ApplicationStatus <> 1 THEN 'Tests can be scheduled for New applications only.'
        WHEN @ApplicationTypeID = 2 AND @TestTypeID <> 1 THEN 'A license renewal needs the vision test only.'
        WHEN dbo.fn_HasPassedTest(@LocalDrivingLicenseApplicationID, @TestTypeID) = 1 THEN 'The applicant already passed this test.'
        WHEN @TestTypeID > 1 AND dbo.fn_HasPassedTest(@LocalDrivingLicenseApplicationID, @TestTypeID - 1) = 0
            THEN 'The applicant must pass the previous test first.'
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.TestAppointments
            WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
              AND TestTypeID = @TestTypeID
              AND IsLocked = 0
        )
            THEN 'The applicant already has an open appointment for this test.'
        WHEN @AppointmentDate < CAST(GETDATE() AS DATE) THEN 'The appointment date cannot be in the past.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    DECLARE @RetakeTestApplicationID INT;

    IF dbo.fn_TestTrialCount(@LocalDrivingLicenseApplicationID, @TestTypeID, NULL) > 0
    BEGIN
        INSERT INTO dbo.Applications
            (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
        SELECT @ApplicantPersonID, GETDATE(), ApplicationTypeID, 3, GETDATE(), ApplicationFees, @CreatedByUserID
        FROM dbo.ApplicationTypes
        WHERE ApplicationTypeID = 7;

        SET @RetakeTestApplicationID = SCOPE_IDENTITY();
    END;

    INSERT INTO dbo.TestAppointments
        (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID)
    SELECT TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, TestTypeFees, @CreatedByUserID, 0, @RetakeTestApplicationID
    FROM dbo.TestTypes
    WHERE TestTypeID = @TestTypeID;

    DECLARE @TestAppointmentID INT = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    SELECT @TestAppointmentID;
END;
GO

/* =========================================================
   4) APPLICATIONS AND LOCAL DRIVING LICENSE APPLICATIONS
   ========================================================= */

CREATE   PROCEDURE dbo.sp_CancelApplication
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Applications WHERE ApplicationID = @ID AND ApplicationStatus = 1)
    BEGIN
        SET @OutputMessage = 'Only New applications can be cancelled.';
        RETURN;
    END;

    UPDATE dbo.Applications
    SET ApplicationStatus = 2, LastStatusDate = GETDATE()
    WHERE ApplicationID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

-- Returns the image file name so the application can delete the image.
CREATE   PROCEDURE dbo.sp_DeletePerson
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN EXISTS (SELECT 1 FROM dbo.Users WHERE PersonID = @ID) THEN 'This person is linked to a user and cannot be deleted.'
        WHEN EXISTS (SELECT 1 FROM dbo.Applications WHERE ApplicantPersonID = @ID) THEN 'This person has applications and cannot be deleted.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    DECLARE @ImagePath NVARCHAR(250) = (SELECT ImagePath FROM dbo.People WHERE PersonID = @ID);

    DELETE FROM dbo.People WHERE PersonID = @ID;

    SELECT @ImagePath;
END;
GO

CREATE PROCEDURE dbo.sp_DeleteUser
    @ID INT,
    @ActionByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN @ID = @ActionByUserID THEN 'You cannot delete your own account.'
        WHEN EXISTS (SELECT 1 FROM dbo.Applications WHERE CreatedByUserID = @ID)
            THEN 'This user has records in the system and cannot be deleted. Freeze the account instead.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    DELETE FROM dbo.Users WHERE UserID = @ID;
END;
GO

/* =========================================================
   7) DETAINED AND INTERNATIONAL LICENSES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_DetainLicense
    @LicenseID INT,
    @FineFees SMALLMONEY,
    @DetainReason NVARCHAR(500),
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN NOT EXISTS (SELECT 1 FROM dbo.Licenses WHERE LicenseID = @LicenseID AND IsActive = 1) THEN 'This license is not active.'
        WHEN dbo.fn_IsLicenseDetained(@LicenseID) = 1 THEN 'This license is already detained.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    INSERT INTO dbo.DetainedLicenses (LicenseID, DetainDate, FineFees, DetainReason, CreatedByUserID, IsReleased)
    VALUES (@LicenseID, GETDATE(), @FineFees, @DetainReason, @CreatedByUserID, 0);

    SELECT SCOPE_IDENTITY();
END;
GO

/* =========================================================
   7) APPLICATION TYPES, TEST TYPES AND LICENSE CLASSES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_GetAllApplicationTypes
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ApplicationTypeID, ApplicationTypeTitle, ApplicationFees, ValidityLength
    FROM dbo.ApplicationTypes
    ORDER BY ApplicationTypeID;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   5) PEOPLE AND COUNTRIES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_GetAllCountries
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CountryID, CountryName FROM dbo.Countries ORDER BY CountryName;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetAllLicenseClasses
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees
    FROM dbo.LicenseClasses
    ORDER BY LicenseClassID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetAllTestTypes
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees
    FROM dbo.TestTypes
    ORDER BY TestTypeID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetApplicationByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.ApplicationID,
        A.ApplicantPersonID,
        P.FullName,
        T.ApplicationTypeTitle,
        A.ApplicationDate,
        A.LastStatusDate,
        dbo.fn_ApplicationStatusName(A.ApplicationStatus) AS [Status],
        A.PaidFees,
        U.UserName AS CreatedByUserName
    FROM dbo.Applications AS A
    INNER JOIN dbo.ApplicationTypes AS T ON T.ApplicationTypeID = A.ApplicationTypeID
    INNER JOIN dbo.People_View AS P ON P.PersonID = A.ApplicantPersonID
    INNER JOIN dbo.Users AS U ON U.UserID = A.CreatedByUserID
    WHERE A.ApplicationID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetApplicationTypeByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ApplicationTypeID, ApplicationTypeTitle, ApplicationFees, ValidityLength
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetDetainByLicenseID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DetainID, DetainDate, DetainReason, FineFees
    FROM dbo.DetainedLicenses
    WHERE LicenseID = @ID AND IsReleased = 0;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetInternationalLicenseByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        N.InternationalLicenseID,
        N.ApplicationID,
        N.IssuedUsingLocalLicenseID,
        N.DriverID,
        V.NationalNo,
        V.FullName,
        P.DateOfBirth,
        P.Gendor,
        P.ImagePath,
        N.IssueDate,
        N.ExpirationDate,
        N.IsActive
    FROM dbo.InternationalLicenses AS N
    INNER JOIN dbo.Drivers AS D ON D.DriverID = N.DriverID
    INNER JOIN dbo.People AS P ON P.PersonID = D.PersonID
    INNER JOIN dbo.People_View AS V ON V.PersonID = D.PersonID
    WHERE N.InternationalLicenseID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   11) LICENSES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_GetLicenseByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.LicenseID,
        I.DriverID,
        D.PersonID,
        I.LicenseClass AS LicenseClassID,
        C.ClassName,
        V.NationalNo,
        V.FullName,
        P.DateOfBirth,
        P.Gendor,
        P.ImagePath,
        I.IssueDate,
        I.ExpirationDate,
        I.Notes,
        I.IsActive,
        dbo.fn_IssueReasonName(I.IssueReason) AS IssueReason,
        dbo.fn_IsLicenseDetained(I.LicenseID) AS IsDetained
    FROM dbo.Licenses AS I
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = I.LicenseClass
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    INNER JOIN dbo.People AS P ON P.PersonID = D.PersonID
    INNER JOIN dbo.People_View AS V ON V.PersonID = D.PersonID
    WHERE I.LicenseID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetLicenseClassByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees
    FROM dbo.LicenseClasses
    WHERE LicenseClassID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetLocalDrivingLicenseApplicationByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        L.LocalDrivingLicenseApplicationID,
        L.ApplicationID,
        A.ApplicantPersonID,
        L.LicenseClassID,
        C.ClassName,
        A.ApplicationDate,
        A.PaidFees,
        U.UserName AS CreatedByUserName,
        dbo.fn_PassedTestCount(L.LocalDrivingLicenseApplicationID) AS PassedTestCount,
        dbo.fn_RequiredTestCount(A.ApplicationTypeID) AS RequiredTestCount,
        I.LicenseID
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = L.LicenseClassID
    INNER JOIN dbo.Users AS U ON U.UserID = A.CreatedByUserID
    LEFT JOIN dbo.Licenses AS I ON I.ApplicationID = A.ApplicationID
    WHERE L.LocalDrivingLicenseApplicationID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

-- The fees and the trial of a test that is not scheduled yet.
CREATE   PROCEDURE dbo.sp_GetNewTestAppointment
    @LocalDrivingLicenseApplicationID INT,
    @TestTypeID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Trial INT = dbo.fn_TestTrialCount(@LocalDrivingLicenseApplicationID, @TestTypeID, NULL);

    SELECT
        L.LocalDrivingLicenseApplicationID,
        Y.TestTypeID,
        Y.TestTypeTitle,
        C.ClassName,
        P.FullName,
        @Trial AS Trial,
        Y.TestTypeFees AS TestFees,
        CASE WHEN @Trial = 0 THEN 0 ELSE R.ApplicationFees END AS RetakeFees,
        GETDATE() AS AppointmentDate
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = L.LicenseClassID
    INNER JOIN dbo.People_View AS P ON P.PersonID = A.ApplicantPersonID
    INNER JOIN dbo.TestTypes AS Y ON Y.TestTypeID = @TestTypeID
    INNER JOIN dbo.ApplicationTypes AS R ON R.ApplicationTypeID = 7
    WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetPersonByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.PersonID,
        P.NationalNo,
        P.FirstName,
        P.SecondName,
        P.ThirdName,
        P.LastName,
        P.DateOfBirth,
        P.Gendor,
        P.[Address],
        P.Phone,
        P.Email,
        P.NationalityCountryID,
        C.CountryName,
        P.ImagePath
    FROM dbo.People AS P
    INNER JOIN dbo.Countries AS C ON C.CountryID = P.NationalityCountryID
    WHERE P.PersonID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

-- Returns nothing (0 in the application) when the national number is not found.
CREATE   PROCEDURE dbo.sp_GetPersonIDByNationalNo
    @NationalNo NVARCHAR(20),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PersonID FROM dbo.People WHERE NationalNo = @NationalNo;

    SET @OutputMessage = 'Success';
END;
GO

-- @ID is the PersonID.
CREATE   PROCEDURE dbo.sp_GetPersonLicenses
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.LicenseID,
        I.ApplicationID,
        C.ClassName,
        I.IssueDate,
        I.ExpirationDate,
        dbo.fn_IssueReasonName(I.IssueReason) AS IssueReason,
        I.IsActive
    FROM dbo.Licenses AS I
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = I.LicenseClass
    WHERE D.PersonID = @ID
    ORDER BY I.LicenseID DESC;

    SET @OutputMessage = 'Success';
END;
GO

-- A scheduled test, used to change its date or to take it (TestDetails_View was used here only).
CREATE   PROCEDURE dbo.sp_GetTestAppointmentByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        N.LocalDrivingLicenseApplicationID,
        N.TestTypeID,
        Y.TestTypeTitle,
        C.ClassName,
        P.FullName,
        dbo.fn_TestTrialCount(N.LocalDrivingLicenseApplicationID, N.TestTypeID, N.TestAppointmentID) AS Trial,
        N.PaidFees AS TestFees,
        ISNULL(R.PaidFees, 0) AS RetakeFees,
        N.AppointmentDate
    FROM dbo.TestAppointments AS N
    INNER JOIN dbo.TestTypes AS Y ON Y.TestTypeID = N.TestTypeID
    INNER JOIN dbo.LocalDrivingLicenseApplications AS L
        ON L.LocalDrivingLicenseApplicationID = N.LocalDrivingLicenseApplicationID
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = L.LicenseClassID
    INNER JOIN dbo.People_View AS P ON P.PersonID = A.ApplicantPersonID
    LEFT JOIN dbo.Applications AS R ON R.ApplicationID = N.RetakeTestApplicationID
    WHERE N.TestAppointmentID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   10) TESTS
   ========================================================= */

CREATE   PROCEDURE dbo.sp_GetTestAppointments
    @LocalDrivingLicenseApplicationID INT,
    @TestTypeID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.TestAppointmentID,
        A.AppointmentDate,
        A.PaidFees,
        A.RetakeTestApplicationID,
        CASE T.TestResult WHEN 1 THEN N'Passed' WHEN 0 THEN N'Failed' ELSE N'Not taken' END AS Result,
        T.Grade,
        T.Notes,
        A.IsLocked
    FROM dbo.TestAppointments AS A
    LEFT JOIN dbo.Tests AS T ON T.TestAppointmentID = A.TestAppointmentID
    WHERE A.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
      AND A.TestTypeID = @TestTypeID
    ORDER BY A.TestAppointmentID DESC;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetTestTypeByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees
    FROM dbo.TestTypes
    WHERE TestTypeID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_GetUserByID
    @ID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT UserID, PersonID, UserName, IsActive FROM dbo.Users WHERE UserID = @ID;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   6) LICENSES
   ========================================================= */

-- Issues the license of a passed application: the first license, or the renewed one.
CREATE   PROCEDURE dbo.sp_IssueDrivingLicense
    @LocalDrivingLicenseApplicationID INT,
    @Notes NVARCHAR(500),
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ApplicationID INT;
    DECLARE @ApplicationTypeID INT;
    DECLARE @ApplicationStatus TINYINT;
    DECLARE @ApplicantPersonID INT;
    DECLARE @LicenseClassID INT;
    DECLARE @DriverID INT;

    SELECT
        @ApplicationID = A.ApplicationID,
        @ApplicationTypeID = A.ApplicationTypeID,
        @ApplicationStatus = A.ApplicationStatus,
        @ApplicantPersonID = A.ApplicantPersonID,
        @LicenseClassID = L.LicenseClassID,
        @DriverID = D.DriverID
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    LEFT JOIN dbo.Drivers AS D ON D.PersonID = A.ApplicantPersonID
    WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;

    DECLARE @OldLicenseID INT =
        (SELECT LicenseID FROM dbo.Licenses WHERE DriverID = @DriverID AND LicenseClass = @LicenseClassID AND IsActive = 1);

    SET @OutputMessage = CASE
        WHEN @ApplicationStatus <> 1 THEN 'The license can be issued for New applications only.'
        WHEN dbo.fn_PassedTestCount(@LocalDrivingLicenseApplicationID) < dbo.fn_RequiredTestCount(@ApplicationTypeID)
            THEN 'The applicant has not passed all the required tests.'
        WHEN @ApplicationTypeID = 1 AND @OldLicenseID IS NOT NULL THEN 'This person already has a license of this class.'
        WHEN @ApplicationTypeID = 2 AND @OldLicenseID IS NULL THEN 'There is no active license to renew.'
        WHEN dbo.fn_IsLicenseDetained(@OldLicenseID) = 1 THEN 'The license to renew is detained. Release it first.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    -- The person becomes a driver once, with the first license.
    IF @DriverID IS NULL
    BEGIN
        INSERT INTO dbo.Drivers (PersonID, CreatedByUserID, CreatedDate)
        VALUES (@ApplicantPersonID, @CreatedByUserID, GETDATE());

        SET @DriverID = SCOPE_IDENTITY();
    END;

    -- A renewal replaces the old license.
    UPDATE dbo.Licenses SET IsActive = 0 WHERE LicenseID = @OldLicenseID;

    -- The issue reason matches the application type: 1 = first time, 2 = renew.
    INSERT INTO dbo.Licenses
        (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
    SELECT
        @ApplicationID, @DriverID, LicenseClassID, GETDATE(), DATEADD(YEAR, DefaultValidityLength, GETDATE()),
        @Notes, ClassFees, 1, @ApplicationTypeID, @CreatedByUserID
    FROM dbo.LicenseClasses
    WHERE LicenseClassID = @LicenseClassID;

    DECLARE @LicenseID INT = SCOPE_IDENTITY();

    UPDATE dbo.Applications SET ApplicationStatus = 3, LastStatusDate = GETDATE() WHERE ApplicationID = @ApplicationID;

    COMMIT TRANSACTION;

    SELECT @LicenseID;
END;
GO

-- Only for an active Class 3 license. An active international license is cancelled and kept in the history.
CREATE   PROCEDURE dbo.sp_IssueInternationalLicense
    @LicenseID INT,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @PersonID INT;
    DECLARE @DriverID INT;
    DECLARE @LicenseClassID INT;
    DECLARE @IsActive BIT;
    DECLARE @ExpirationDate DATETIME;

    SELECT
        @PersonID = D.PersonID,
        @DriverID = D.DriverID,
        @LicenseClassID = I.LicenseClass,
        @IsActive = I.IsActive,
        @ExpirationDate = I.ExpirationDate
    FROM dbo.Licenses AS I
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    WHERE I.LicenseID = @LicenseID;

    SET @OutputMessage = CASE
        WHEN @LicenseClassID <> 3 THEN 'The international license is for Class 3 (ordinary driving license) only.'
        WHEN @IsActive = 0 THEN 'This license is not active.'
        WHEN @ExpirationDate <= GETDATE() THEN 'This license has expired.'
        WHEN dbo.fn_IsLicenseDetained(@LicenseID) = 1 THEN 'This license is detained. Release it first.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Applications
        (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    SELECT @PersonID, GETDATE(), ApplicationTypeID, 3, GETDATE(), ApplicationFees, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = 6;

    DECLARE @ApplicationID INT = SCOPE_IDENTITY();

    UPDATE dbo.InternationalLicenses SET IsActive = 0 WHERE DriverID = @DriverID AND IsActive = 1;

    INSERT INTO dbo.InternationalLicenses
        (ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
    SELECT @ApplicationID, @DriverID, @LicenseID, GETDATE(), DATEADD(YEAR, ISNULL(ValidityLength, 1), GETDATE()), 1, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = 6;

    DECLARE @InternationalLicenseID INT = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    SELECT @InternationalLicenseID;
END;
GO

/* =========================================================
   2) USERS: @Password, @CurrentPassword and @NewPassword are SHA-256 hashes
   ========================================================= */

CREATE   PROCEDURE dbo.sp_Login
    @UserName NVARCHAR(20),
    @Password NVARCHAR(64),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserID INT;
    DECLARE @IsActive BIT;

    SELECT @UserID = UserID, @IsActive = IsActive
    FROM dbo.Users
    WHERE UserName = @UserName AND [Password] = @Password;

    SET @OutputMessage = CASE
        WHEN @UserID IS NULL THEN 'Invalid user name or password.'
        WHEN @IsActive = 0 THEN 'This account is frozen. Contact your admin.'
        ELSE 'Success'
    END;

    IF @OutputMessage = 'Success'
        SELECT @UserID;
END;
GO

-- The fine and the release fees are paid through a Release application.
CREATE   PROCEDURE dbo.sp_ReleaseDetainedLicense
    @LicenseID INT,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @DetainID INT;
    DECLARE @PersonID INT;

    SELECT @DetainID = T.DetainID, @PersonID = D.PersonID
    FROM dbo.DetainedLicenses AS T
    INNER JOIN dbo.Licenses AS I ON I.LicenseID = T.LicenseID
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    WHERE T.LicenseID = @LicenseID AND T.IsReleased = 0;

    IF @DetainID IS NULL
    BEGIN
        SET @OutputMessage = 'This license is not detained.';
        RETURN;
    END;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Applications
        (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    SELECT @PersonID, GETDATE(), ApplicationTypeID, 3, GETDATE(), ApplicationFees, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = 5;

    DECLARE @ReleaseApplicationID INT = SCOPE_IDENTITY();

    UPDATE dbo.DetainedLicenses
    SET IsReleased = 1,
        ReleaseDate = GETDATE(),
        ReleasedByUserID = @CreatedByUserID,
        ReleaseApplicationID = @ReleaseApplicationID
    WHERE DetainID = @DetainID;

    COMMIT TRANSACTION;

    SET @OutputMessage = 'Success';
    SELECT @ReleaseApplicationID;
END;
GO

-- @ApplicationTypeID: 3 = lost, 4 = damaged. The new license keeps the old expiration date.
CREATE   PROCEDURE dbo.sp_ReplaceLicense
    @LicenseID INT,
    @ApplicationTypeID INT,
    @CreatedByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @PersonID INT;
    DECLARE @IsActive BIT;
    DECLARE @ExpirationDate DATETIME;

    SELECT @PersonID = D.PersonID, @IsActive = I.IsActive, @ExpirationDate = I.ExpirationDate
    FROM dbo.Licenses AS I
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    WHERE I.LicenseID = @LicenseID;

    SET @OutputMessage = CASE
        WHEN @IsActive = 0 THEN 'This license is not active.'
        WHEN @ExpirationDate <= GETDATE() THEN 'This license has expired. Renew it instead.'
        WHEN dbo.fn_IsLicenseDetained(@LicenseID) = 1 THEN 'This license is detained. Release it first.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Applications
        (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    SELECT @PersonID, GETDATE(), ApplicationTypeID, 3, GETDATE(), ApplicationFees, @CreatedByUserID
    FROM dbo.ApplicationTypes
    WHERE ApplicationTypeID = @ApplicationTypeID;

    INSERT INTO dbo.Licenses
        (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
    SELECT
        SCOPE_IDENTITY(), DriverID, LicenseClass, GETDATE(), ExpirationDate, Notes, 0, 1,
        CASE @ApplicationTypeID WHEN 4 THEN 3 ELSE 4 END, @CreatedByUserID
    FROM dbo.Licenses
    WHERE LicenseID = @LicenseID;

    DECLARE @NewLicenseID INT = SCOPE_IDENTITY();

    UPDATE dbo.Licenses SET IsActive = 0 WHERE LicenseID = @LicenseID;

    COMMIT TRANSACTION;

    SELECT @NewLicenseID;
END;
GO

/* =========================================================
   8) APPLICATIONS
   ========================================================= */

CREATE   PROCEDURE dbo.sp_SearchApplications
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.ApplicationID,
        T.ApplicationTypeTitle,
        P.NationalNo,
        P.FullName,
        A.ApplicationDate,
        A.PaidFees,
        dbo.fn_ApplicationStatusName(A.ApplicationStatus) AS [Status],
        U.UserName AS CreatedByUserName,
        A.ApplicationTypeID,
        L.LocalDrivingLicenseApplicationID
    FROM dbo.Applications AS A
    INNER JOIN dbo.ApplicationTypes AS T ON T.ApplicationTypeID = A.ApplicationTypeID
    INNER JOIN dbo.People_View AS P ON P.PersonID = A.ApplicantPersonID
    INNER JOIN dbo.Users AS U ON U.UserID = A.CreatedByUserID
    LEFT JOIN dbo.LocalDrivingLicenseApplications AS L ON L.ApplicationID = A.ApplicationID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'Application ID' AND A.ApplicationID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo = @SearchValue)
       OR (@FilterBy = 'Full Name' AND P.FullName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Status' AND dbo.fn_ApplicationStatusName(A.ApplicationStatus) = @SearchValue)
    ORDER BY A.ApplicationID DESC;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   12) DETAINED LICENSES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_SearchDetainedLicenses
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        T.DetainID,
        T.LicenseID,
        P.NationalNo,
        P.FullName,
        T.DetainDate,
        T.DetainReason,
        T.FineFees,
        T.IsReleased,
        T.ReleaseDate,
        T.ReleaseApplicationID,
        P.PersonID
    FROM dbo.DetainedLicenses AS T
    INNER JOIN dbo.Licenses AS I ON I.LicenseID = T.LicenseID
    INNER JOIN dbo.Drivers AS D ON D.DriverID = I.DriverID
    INNER JOIN dbo.People_View AS P ON P.PersonID = D.PersonID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'Detain ID' AND T.DetainID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'License ID' AND T.LicenseID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo = @SearchValue)
       OR (@FilterBy = 'Full Name' AND P.FullName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Is Released' AND T.IsReleased = CASE @SearchValue WHEN 'Yes' THEN 1 ELSE 0 END)
    ORDER BY T.DetainID DESC;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_SearchDrivers
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.DriverID,
        D.PersonID,
        P.NationalNo,
        P.FullName,
        D.CreatedDate,
        (SELECT COUNT(*) FROM dbo.Licenses AS I WHERE I.DriverID = D.DriverID AND I.IsActive = 1) AS ActiveLicenses
    FROM dbo.Drivers AS D
    INNER JOIN dbo.People_View AS P ON P.PersonID = D.PersonID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'Driver ID' AND D.DriverID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'Person ID' AND D.PersonID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo = @SearchValue)
       OR (@FilterBy = 'Full Name' AND P.FullName LIKE '%' + @SearchValue + '%')
    ORDER BY D.DriverID DESC;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   13) INTERNATIONAL LICENSES AND DRIVERS
   ========================================================= */

CREATE   PROCEDURE dbo.sp_SearchInternationalLicenses
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        N.InternationalLicenseID,
        N.ApplicationID,
        N.IssuedUsingLocalLicenseID,
        P.NationalNo,
        P.FullName,
        N.IssueDate,
        N.ExpirationDate,
        N.IsActive,
        P.PersonID
    FROM dbo.InternationalLicenses AS N
    INNER JOIN dbo.Drivers AS D ON D.DriverID = N.DriverID
    INNER JOIN dbo.People_View AS P ON P.PersonID = D.PersonID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'International License ID' AND N.InternationalLicenseID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'Local License ID' AND N.IssuedUsingLocalLicenseID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'Person ID' AND P.PersonID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo = @SearchValue)
       OR (@FilterBy = 'Is Active' AND N.IsActive = CASE @SearchValue WHEN 'Yes' THEN 1 ELSE 0 END)
    ORDER BY N.InternationalLicenseID DESC;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   9) LOCAL DRIVING LICENSE APPLICATIONS
   ========================================================= */

CREATE   PROCEDURE dbo.sp_SearchLocalDrivingLicenseApplications
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        L.LocalDrivingLicenseApplicationID,
        CASE A.ApplicationTypeID WHEN 2 THEN N'Renew' ELSE N'New License' END AS ServiceName,
        C.ClassName,
        P.NationalNo,
        P.FullName,
        A.ApplicationDate,
        dbo.fn_PassedTestCount(L.LocalDrivingLicenseApplicationID) AS PassedTestCount,
        dbo.fn_ApplicationStatusName(A.ApplicationStatus) AS [Status],
        A.ApplicationID,
        A.ApplicationTypeID,
        A.ApplicantPersonID,
        dbo.fn_RequiredTestCount(A.ApplicationTypeID) AS RequiredTestCount,
        I.LicenseID
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    INNER JOIN dbo.LicenseClasses AS C ON C.LicenseClassID = L.LicenseClassID
    INNER JOIN dbo.People_View AS P ON P.PersonID = A.ApplicantPersonID
    LEFT JOIN dbo.Licenses AS I ON I.ApplicationID = A.ApplicationID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'L.D.L App ID' AND L.LocalDrivingLicenseApplicationID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo = @SearchValue)
       OR (@FilterBy = 'Full Name' AND P.FullName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Status' AND dbo.fn_ApplicationStatusName(A.ApplicationStatus) = @SearchValue)
    ORDER BY L.LocalDrivingLicenseApplicationID DESC;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_SearchPeople
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.PersonID,
        P.NationalNo,
        P.FirstName,
        P.SecondName,
        P.ThirdName,
        P.LastName,
        CASE P.Gendor WHEN 0 THEN 'Male' ELSE 'Female' END AS Gender,
        P.DateOfBirth,
        C.CountryName AS Nationality,
        P.Phone,
        P.Email
    FROM dbo.People AS P
    INNER JOIN dbo.Countries AS C ON C.CountryID = P.NationalityCountryID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'Person ID' AND P.PersonID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'National No' AND P.NationalNo LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'First Name' AND P.FirstName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Second Name' AND P.SecondName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Third Name' AND P.ThirdName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Last Name' AND P.LastName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Gender' AND P.Gendor = CASE @SearchValue WHEN 'Male' THEN 0 ELSE 1 END)
       OR (@FilterBy = 'Nationality' AND C.CountryName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Phone' AND P.Phone LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Email' AND P.Email LIKE '%' + @SearchValue + '%')
    ORDER BY P.PersonID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_SearchUsers
    @FilterBy NVARCHAR(30),
    @SearchValue NVARCHAR(100),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT U.UserID, U.PersonID, P.FullName, U.UserName, U.IsActive
    FROM dbo.Users AS U
    INNER JOIN dbo.People_View AS P ON P.PersonID = U.PersonID
    WHERE @FilterBy = 'None'
       OR (@FilterBy = 'User ID' AND U.UserID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'Person ID' AND U.PersonID = TRY_CAST(@SearchValue AS INT))
       OR (@FilterBy = 'Full Name' AND P.FullName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'User Name' AND U.UserName LIKE '%' + @SearchValue + '%')
       OR (@FilterBy = 'Is Active' AND U.IsActive = CASE @SearchValue WHEN 'Yes' THEN 1 ELSE 0 END)
    ORDER BY U.UserID;

    SET @OutputMessage = 'Success';
END;
GO

/* =========================================================
   3) APPLICATION TYPES, TEST TYPES AND LICENSE CLASSES
   ========================================================= */

CREATE   PROCEDURE dbo.sp_UpdateApplicationType
    @ApplicationTypeID INT,
    @ApplicationTypeTitle NVARCHAR(150),
    @ApplicationFees SMALLMONEY,
    @ValidityLength TINYINT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ApplicationTypes
    SET ApplicationTypeTitle = @ApplicationTypeTitle,
        ApplicationFees = @ApplicationFees,
        ValidityLength = @ValidityLength
    WHERE ApplicationTypeID = @ApplicationTypeID;

    SET @OutputMessage = 'Success';
END;
GO

-- The classes are fixed, only the age, the validity and the fees can change.
CREATE   PROCEDURE dbo.sp_UpdateLicenseClass
    @LicenseClassID INT,
    @MinimumAllowedAge TINYINT,
    @DefaultValidityLength TINYINT,
    @ClassFees SMALLMONEY,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.LicenseClasses
    SET MinimumAllowedAge = @MinimumAllowedAge,
        DefaultValidityLength = @DefaultValidityLength,
        ClassFees = @ClassFees
    WHERE LicenseClassID = @LicenseClassID;

    SET @OutputMessage = 'Success';
END;
GO

-- Only the license class of a New application can change.
CREATE   PROCEDURE dbo.sp_UpdateLocalDrivingLicenseApplication
    @LocalDrivingLicenseApplicationID INT,
    @LicenseClassID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ApplicantPersonID INT;
    DECLARE @ApplicationTypeID INT;
    DECLARE @ApplicationStatus TINYINT;
    DECLARE @OldLicenseClassID INT;

    SELECT
        @ApplicantPersonID = A.ApplicantPersonID,
        @ApplicationTypeID = A.ApplicationTypeID,
        @ApplicationStatus = A.ApplicationStatus,
        @OldLicenseClassID = L.LicenseClassID
    FROM dbo.LocalDrivingLicenseApplications AS L
    INNER JOIN dbo.Applications AS A ON A.ApplicationID = L.ApplicationID
    WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;

    SET @OutputMessage = CASE
        WHEN @ApplicationStatus <> 1 OR @ApplicationTypeID <> 1 THEN 'Only New license applications can be edited.'
        WHEN @LicenseClassID <> @OldLicenseClassID
         AND EXISTS (SELECT 1 FROM dbo.TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)
            THEN 'The license class cannot be changed after a test is scheduled.'
        ELSE ISNULL(dbo.fn_ValidateLocalApplication(@ApplicantPersonID, @LicenseClassID, @LocalDrivingLicenseApplicationID), 'Success')
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    UPDATE dbo.LocalDrivingLicenseApplications
    SET LicenseClassID = @LicenseClassID
    WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;
END;
GO

CREATE PROCEDURE dbo.sp_UpdatePerson
    @PersonID INT,
    @NationalNo NVARCHAR(20),
    @FirstName NVARCHAR(20),
    @SecondName NVARCHAR(20),
    @ThirdName NVARCHAR(20),
    @LastName NVARCHAR(20),
    @DateOfBirth DATETIME,
    @Gendor TINYINT,
    @Address NVARCHAR(500),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(50),
    @NationalityCountryID INT,
    @ImagePath NVARCHAR(250),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.People WHERE NationalNo = @NationalNo AND PersonID <> @PersonID)
    BEGIN
        SET @OutputMessage = 'This National No is already used by another person.';
        RETURN;
    END;

    UPDATE dbo.People
    SET NationalNo = @NationalNo,
        FirstName = @FirstName,
        SecondName = @SecondName,
        ThirdName = @ThirdName,
        LastName = @LastName,
        DateOfBirth = @DateOfBirth,
        Gendor = @Gendor,
        [Address] = @Address,
        Phone = @Phone,
        Email = @Email,
        NationalityCountryID = @NationalityCountryID,
        ImagePath = @ImagePath
    WHERE PersonID = @PersonID;

    SET @OutputMessage = 'Success';
END;
GO

CREATE PROCEDURE dbo.sp_UpdateTestAppointment
    @TestAppointmentID INT,
    @AppointmentDate DATETIME,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN EXISTS (SELECT 1 FROM dbo.TestAppointments WHERE TestAppointmentID = @TestAppointmentID AND IsLocked = 1)
            THEN 'The test was already taken, the appointment cannot be changed.'
        WHEN @AppointmentDate < CAST(GETDATE() AS DATE) THEN 'The appointment date cannot be in the past.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    UPDATE dbo.TestAppointments SET AppointmentDate = @AppointmentDate WHERE TestAppointmentID = @TestAppointmentID;
END;
GO

-- The test types are fixed, only the fees can change.
CREATE   PROCEDURE dbo.sp_UpdateTestType
    @TestTypeID INT,
    @TestTypeFees SMALLMONEY,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.TestTypes SET TestTypeFees = @TestTypeFees WHERE TestTypeID = @TestTypeID;

    SET @OutputMessage = 'Success';
END;
GO

-- The password is changed from its own screen. IsActive = 0 freezes the account.
CREATE   PROCEDURE dbo.sp_UpdateUser
    @UserID INT,
    @PersonID INT,
    @UserName NVARCHAR(20),
    @IsActive BIT,
    @ActionByUserID INT,
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @OutputMessage = CASE
        WHEN EXISTS (SELECT 1 FROM dbo.Users WHERE PersonID = @PersonID AND UserID <> @UserID) THEN 'This person already has a user account.'
        WHEN EXISTS (SELECT 1 FROM dbo.Users WHERE UserName = @UserName AND UserID <> @UserID) THEN 'This user name is already used.'
        WHEN @UserID = @ActionByUserID AND @IsActive = 0 THEN 'You cannot freeze your own account.'
        ELSE 'Success'
    END;

    IF @OutputMessage <> 'Success'
        RETURN;

    UPDATE dbo.Users
    SET PersonID = @PersonID, UserName = @UserName, IsActive = @IsActive
    WHERE UserID = @UserID;
END;
GO

CREATE PROCEDURE dbo.sp_UpdateUserPassword
    @UserID INT,
    @CurrentPassword NVARCHAR(64),
    @NewPassword NVARCHAR(64),
    @OutputMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID AND [Password] = @CurrentPassword)
    BEGIN
        SET @OutputMessage = 'The current password is wrong.';
        RETURN;
    END;

    UPDATE dbo.Users SET [Password] = @NewPassword WHERE UserID = @UserID;

    SET @OutputMessage = 'Success';
END;
GO

SET NOEXEC OFF;
GO
