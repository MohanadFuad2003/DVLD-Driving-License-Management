<h1 align="center">🚗 DVLD – Driving & Vehicle License Department</h1>

<p align="center">
  A Windows desktop system that manages driving licenses: from the first application to renewal, replacement, detention and international licenses.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=for-the-badge" alt="Windows Forms">
  <img src="https://img.shields.io/badge/Data-Dapper-5C2D91?style=for-the-badge" alt="Dapper">
  <img src="https://img.shields.io/badge/SQL%20Server-Stored%20Procedures-CC2927?style=for-the-badge" alt="SQL Server">
</p>

---

## 💡 The idea

A person comes to the department to get a driving license. The employee opens an application for the license class the person wants and collects the fees. The person then has to pass three tests in order: **vision**, **written** and **street**. When the three tests are passed, the license is issued and the person becomes a driver in the system.

After that, the same system handles everything that can happen to the license: renewing it when it expires, replacing it when it is lost or damaged, detaining it for a violation and releasing it after the fine is paid, and issuing an international license.

## 🔄 How a license is issued

```mermaid
flowchart LR
    A[Person] --> B[Application<br/>license class + fees]
    B --> C[Vision test]
    C --> D[Written test]
    D --> E[Street test]
    E --> F[License issued]
    F --> G[Person becomes a driver]
```

Every test has an appointment and a fee. A failed test can be taken again with a new appointment and a retake fee.

## 🧾 Services

| Service | What it does |
|---|---|
| New local license | The first license of a class, after passing the three tests |
| Retake test | A new appointment after failing a test |
| Renew license | A new license for an expired one, after a new vision test |
| Replace lost license | A new copy of the license with the same expiry date |
| Replace damaged license | A new copy of the license with the same expiry date |
| Release detained license | The fine is paid and the license is given back |
| International license | For drivers with an active ordinary car license (class 3) |

## 📏 Main rules

- Every license class has a minimum age (18 or 21), a validity period and its own fees.
- A person holds one license per class and cannot open two applications for the same class.
- The tests are passed in order: vision, then written, then street.
- A detained license cannot be renewed, replaced or used for an international license until it is released.
- A new international license cancels the active one, and the old ones stay in the history.
- Every application, test and license keeps the user who created it and the date.

## 🗂️ Management

- **People** and **users**: add, edit, delete and search. A user account can be frozen, and users change their own password.
- **Drivers** and the **license history** of each person (local and international).
- **Applications**: search by application number or national number, and filter by status.
- **Settings**: the fees of the applications and the tests, and the age, validity and fees of each license class.

## 🧱 Architecture

```mermaid
flowchart LR
    A[WindowsForms_DVLD<br/>Screens] --> B[DVLD_Business<br/>Checks]
    B --> C[DVLD_DataAccsess<br/>Dapper]
    C --> D[(SQL Server<br/>Stored procedures)]
    A -.-> E[DVLD_Domain<br/>DTOs]
    B -.-> E
    C -.-> E
```

Each layer has one job:

- The **screens** show the data and send what the user entered.
- The **business layer** checks the input.
- The **data layer** calls one stored procedure through Dapper.
- The **stored procedure** applies the rules and returns `Success` or a clear message, which the screen shows as it is.

## 🛠️ Tech stack

- **Language:** C#
- **UI:** Windows Forms (.NET Framework 4.8)
- **Database:** SQL Server with stored procedures
- **Data access:** Dapper, with async calls so the screens stay responsive
- **Security:** passwords are saved as SHA-256 hashes, and every query uses parameters
- **Tools:** Visual Studio, SQL Server Management Studio

## ▶️ Getting started

1. Clone the repository.
2. Copy `Database/DVLD.bak` to the backup folder of your SQL Server, for example `C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup`. In SQL Server Management Studio right-click **Databases**, choose **Restore Database**, then **Device**, select the file and press **OK**. The backup needs SQL Server 2025 or later.
3. The backup has one user, **admin**, with no password yet. Write your own password in this line and run it:

   ```sql
   UPDATE DVLD.dbo.Users
   SET [Password] = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'WRITE_A_PASSWORD_HERE'), 2)
   WHERE UserName = N'admin';
   ```

4. The connection string in `WindowsForms_DVLD/App.config` uses the default SQL Server on the same computer (`.`). Change it if your server has another name.
5. Open `DVLD.slnx` in Visual Studio 2022 (17.13 or later), right-click **WindowsForms_DVLD** and choose **Set as Startup Project**, then press **F5**. Visual Studio downloads Dapper automatically.
6. Sign in with the user name **admin** and the password you wrote.

> People photos are saved in `Desktop\DVLD\PeopleImages`.

---

<p align="center">Built by <a href="https://github.com/MohanadFuad2003">Muhannad Al-Oshaibe</a></p>
