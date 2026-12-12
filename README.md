# Car Rental Management System (VB.NET)

A desktop **Car Rental Management System** built with **VB.NET (Windows Forms)** and **Microsoft Access (`.mdb`)** for managing vehicles, customers, rental bookings, returns, and administrator accounts.

## Features

- **Admin Authentication (`LogIn`)**: Secure login validated against the `Admin` table using parameterized `OleDb` queries.
- **Dashboard (`Main_Form`)**: Central navigation hub with transaction menus (`Book`, `Borrowed Details`) and quick-access modules (`Cars`, `Add Cars`, `Customers`, `Add Admin`, `Log Out`, `Exit`).
- **Vehicle Management (`AddCar`, `ListOfCars`)**: Add new cars with plate number, model, color, quantity, daily rental rate, and vehicle photo upload; view, edit, refresh, or delete existing cars.
- **Customer Management (`Customers`)**: Add, update, delete, and search customer records.
- **Rental Booking & Borrowed Details (`Form2`, `Form3`)**: Create car rental bookings with automatic `Total Due` calculation (`Rent/Day * No. of Days`) and track borrowed vehicle records.
- **Vehicle Returns (`frmReturn`, `Returned_Details`)**: Record and manage returned vehicle details.
- **Admin Management (`AddAdmin`)**: Add, update, and remove administrator accounts.

## Tech Stack

- **Language / UI**: VB.NET, Windows Forms
- **Target Framework**: .NET Framework 4.8 (`x86`)
- **Database**: Microsoft Access (`CarRentalSystem1.mdb`) via `System.Data.OleDb` (`Microsoft.Jet.OLEDB.4.0`)

## Project Structure

```text
Car Rental System VB.NET/
├── CarRentalSystem/
│   ├── FinalCarRentalSystem.sln
│   ├── FinalCarRentalSystem/
│   │   ├── Forms/                  # Windows Forms UI and code-behind
│   │   ├── My Project/             # Application settings & assembly metadata
│   │   ├── Resources/              # Embedded application image assets
│   │   ├── *DataSet.xsd            # Typed DataSets & TableAdapters
│   │   ├── CarRentalSystem1.mdb    # Microsoft Access database (copied to output dir)
│   │   ├── app.config              # Connection string & .NET 4.8 runtime config
│   │   └── FinalCarRentalSystem.vbproj
│   └── Resources/                  # Additional design image assets
├── .gitignore
└── README.md
```

## Getting Started

### Prerequisites

- Windows OS
- **Visual Studio 2019 / 2022** (with `.NET desktop development` workload and `.NET Framework 4.8` targeting pack) or **MSBuild**
- Microsoft Jet 4.0 OLE DB Provider (included on Windows for 32-bit/`x86` applications)

### Build & Run

1. Clone the repository:
   ```bash
   git clone https://github.com/Mohan2101/Car-Rental-Management.git
   cd Car-Rental-Management
   ```
2. Open `CarRentalSystem/FinalCarRentalSystem.sln` in Visual Studio.
3. Ensure the build platform remains **`x86`** (configured automatically under `Any CPU` -> `x86` in `.vbproj`), because `Microsoft.Jet.OLEDB.4.0` is a 32-bit provider.
4. Build and run (`F5`), or build from command line with MSBuild:
   ```powershell
   msbuild CarRentalSystem\FinalCarRentalSystem.sln /t:Rebuild /p:Configuration=Release
   ```

### Default Login Credentials

- **Username**: `admin`
- **Password**: `admin`

> **Note**: Update or remove default administrator credentials via **Add Admin** after initial setup.

## Database Configuration

The connection string is configured in `CarRentalSystem/FinalCarRentalSystem/app.config` using `|DataDirectory|\CarRentalSystem1.mdb`, and `CarRentalSystem1.mdb` is automatically copied to the build output folder (`bin\Debug` or `bin\Release`), so no hardcoded local file paths are required.
