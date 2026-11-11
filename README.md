<h1 align="center">🚗 DVLD – Driving & Vehicle License Department</h1>

<p align="center">
  A Windows desktop system that covers the full driving license lifecycle, built with a clean three-tier design.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=for-the-badge" alt="Windows Forms">
  <img src="https://img.shields.io/badge/Data-ADO.NET-5C2D91?style=for-the-badge" alt="ADO.NET">
  <img src="https://img.shields.io/badge/SQL%20Server-Stored%20Procedures-CC2927?style=for-the-badge" alt="SQL Server">
</p>

---

## ✨ Features

- 🔑 **Login and users**: sign in, manage users, link a user to a person, change password
- 🧑 **People management**: add, edit, delete, find and filter people, with input validation
- 🧾 **Applications**: local driving license applications, application types and fees
- 🧪 **Tests**: vision, written and street tests with appointments, results and retakes
- 🪪 **Licenses**: issue, renew and replace licenses, plus international licenses
- 🚫 **Detain and release**: detain a license and release it after paying the fine

> 📁 This repository contains the core modules: people, users, application types, test types and local driving license applications.

## 🧱 Architecture

```mermaid
flowchart LR
    A[WindowsForms_DVLD<br/>Presentation layer] --> B[DVLD_Business<br/>Business layer]
    B --> C[DVLD_DataAccsess<br/>Data access layer]
    C --> D[(SQL Server<br/>Stored Procedures)]
    A -.-> E[DVLD_Domain<br/>Shared DTOs]
    B -.-> E
    C -.-> E
```

| Project | Responsibility |
|---|---|
| `WindowsForms_DVLD` | Presentation layer: forms and reusable user controls |
| `DVLD_Business` | Business layer: validation and business rules |
| `DVLD_DataAccsess` | Data access layer: a generic ADO.NET helper over stored procedures |
| `DVLD_Domain` | DTOs and a generic response type shared by all layers |

## 🛠️ Tech stack

- **Language:** C#
- **UI:** Windows Forms (.NET Framework 4.8)
- **Data access:** ADO.NET with SQL Server stored procedures
- **Tools:** Visual Studio, SQL Server Management Studio

## ▶️ Getting started

1. Clone the repository.
2. Create the DVLD database in SQL Server with its stored procedures.
3. Update the connection string in the data access layer.
4. Open the solution in Visual Studio, set `WindowsForms_DVLD` as the startup project and press **F5**.

---

<p align="center">Built by <a href="https://github.com/MohanadFuad2003">Muhannad Al-Oshaibe</a></p>
