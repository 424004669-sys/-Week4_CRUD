# Week4_CRUD

Student Queue Management System
Project Overview

The Student Queue Management System is a Windows Forms application developed to manage student queue records. It allows users to add, view, update, and delete records through a database-connected interface.

Features
- Add student records
- View student records
- Update existing records
- Delete selected records
- Input validation
- Parameterized SQL queries
- Database error handling
  
Prerequisites
- Windows operating system
- Visual Studio with .NET desktop development workload
- Compatible .NET version
- SQL Server
- SQL Server Management Studio or another SQL query tool
  
Database Setup
1. Open SQL Server Management Studio.
2. Connect to your local SQL Server instance.
3. Open and execute setup.sql.
4. Configure the database connection in StudentRepository.cs to match your local SQL Server instance.
5. Do not include database passwords in the repository.
   
How to Run
1. Clone or download this repository.
2. Open Week3_Prototype.slnx in Visual Studio.
3. Restore the required dependencies.
4. Build the solution.
5. Press F5 to run the application.

Class Design
- Student.cs — Represents student records.
- StudentRepository.cs — Handles database operations.
- Form1.cs — Handles the user interface and user actions.
- Program.cs — Serves as the application entry point.
Testing

The system will be verified using CRUD operations, valid and invalid inputs, boundary values, apostrophes, and database connection failure.

Academic Purpose

Developed for ITELEC2 — C# Language, National Teachers College, BSIT.
Week 5 — Milestone 1: Midterm Preparation and Defense.
