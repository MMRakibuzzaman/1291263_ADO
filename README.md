# Player Management System (ADO.NET WinForms)

## 📌 Project Overview
This is a comprehensive **Windows Forms Application** built with C# and **ADO.NET**. It implements a **Master-Detail** relationship to manage Cricket Players (Master) and their Team History (Detail).

The application demonstrates advanced database interactions, including transaction management, stored procedures, and dynamic image handling.

## ⚙️ Tech Stack
* **Language:** C# (Windows Forms)
* **Database:** Microsoft SQL Server
* **Data Access:** ADO.NET (Raw SQL & Stored Procedures)
* **Reporting:** Crystal Reports

## 🚀 Key Features

### 1. Master-Detail Data Entry
* **Complex Save Operation:** Saves a Player and multiple Team records simultaneously using `SqlTransaction`. If any part fails, the entire operation rolls back to ensure data integrity.
* **Dynamic Dropdowns:** Populates City and Role comboboxes dynamically from the database.

### 2. CRUD Operations
* **Update & Delete:** Full ability to edit player details, update their team history, or delete records entirely.
* **Image Handling:** Uploads player photos, saves them to a local folder, and stores the file path/binary data in the database.

### 3. Advanced Search & Navigation
* **Data Binding:** Uses `BindingSource` for efficient navigation (Next, Previous, First, Last).
* **Search:** Filter players by ID or Name.

### 4. Reporting
* Integrated **Crystal Reports** to generate printable lists of players and their stats.

## 📂 Database Setup
To run this project, you need to set up the database:

1.  Open SQL Server Management Studio (SSMS).
2.  Run the provided `SQL/Script.sql` file (if available) or create the tables manually:
    * `Cities`, `Roles`, `MasterTeams`
    * `Player` (Master Table)
    * `Team` (Detail Table - Foreign Key to Player)
    * `Staff` (Managed via Stored Procedure `spStaff`)
3.  Update the **Connection String** in `App.config` to match your SQL Server instance.

## 🛠️ How to Run
1.  Clone the repository.
2.  Open the `.sln` file in Visual Studio.
3.  Rebuild the solution to restore packages.
4.  Ensure your database connection string is correct.
5.  Press **F5** to run.