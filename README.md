# Hospital Patient Tracking System

A desktop patient-tracking application built with **C# Windows Forms** and **Microsoft SQL Server**. The project provides a basic interface for user registration and sign-in, and for managing patient records.

## Features

- User registration and sign-in
- Patient record listing in a data grid
- Add, update, and delete patient records
- Patient details including name, surname, national ID, phone, age, gender, complaint, and record date
- Department and patient-status selections populated from the database
- A yes/no field for the patient's deceased status
- A form entry point for statistics

## Tech Stack

- C#
- .NET Windows Forms
- Microsoft SQL Server
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, and `DataTable`)
- SQL Server stored procedures

## Project Structure

The Windows Forms source is located under:

`Hastane Yonetim/Hasta_Takip_Sistemi/Hasta_Takip_Sistemi/`

Main form files include:

- `Form1.cs` — sign-in screen and navigation to registration / main screen
- `KayıtFormu.cs` — user registration
- `AnaSayfaFormu.cs` — patient record operations
- `frmSqlBaglanti.cs` — SQL Server connection configuration

## Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- Microsoft SQL Server / SQL Server Express
- A database configured with the tables and stored procedures expected by the application

## Setup

1. Clone this repository.
2. Open the solution or project file under `Hastane Yonetim/Hasta_Takip_Sistemi/` in Visual Studio.
3. Create and configure the SQL Server database required by the application.
4. Make sure the database contains the stored procedures referenced by the source code:
   - `girisYap`
   - `kayitOl`
   - `listele`
   - `durumDoldur`
   - `bolumDoldur`
   - `kaydet`
   - `sil`
   - `guncelle`
5. Update the connection string in `frmSqlBaglanti.cs` to match your SQL Server instance and database.
6. Build and run the project from Visual Studio.

> **Database limitation:** A database creation script and the stored-procedure definitions were not found in the repository during this review. You must supply the matching database objects separately; the README does not invent a schema or SQL commands that have not been verified.

## Security Notes

- The current C# registration and sign-in forms pass the password textbox value directly to the `kayitOl` and `girisYap` stored procedures. The stored-procedure definitions are not available here, so password hashing and secure storage cannot be confirmed.
- Before using this application with real accounts, update the database logic to store passwords using a modern salted password-hashing algorithm and verify them securely. Never store plaintext passwords.
- Do not commit real credentials, patient records, or other personal data to the repository.
- `frmSqlBaglanti.cs` currently contains a machine-specific SQL Server instance name. Replace it with your own local configuration; avoid committing production credentials.

## Project Status

This is an academic desktop application project. The README describes behavior visible in the current source code. Database setup, password handling, and end-to-end execution still need verification in the target environment.
