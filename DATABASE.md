# Database Design

Database: `SmartAssetManagerDB`

This project uses SQL Server LocalDB with schema and seed scripts located in [SmartAssetManager.WinForms/Database](/C:/Users/Admin/source/repos/smart-asset-manager/SmartAssetManager.WinForms/Database).

## Tables

### Users

- Primary key: `UserId`
- Purpose: stores application users and access roles
- Important columns:
  - `Username` unique
  - `PasswordHash`
  - `Role`
  - `IsActive`
  - `LastLoginAt`

### Categories

- Primary key: `CategoryId`
- Purpose: reusable asset categories such as Laptop, Projector, Router, and Lab Equipment
- Important columns:
  - `Name` unique
  - `Description`

### Assets

- Primary key: `AssetId`
- Foreign key: `CategoryId -> Categories.CategoryId`
- Purpose: core school inventory records
- Important columns:
  - `AssetName`
  - `SerialNumber` unique
  - `BarcodeValue`
  - `PurchaseDate`
  - `PurchasePrice`
  - `Location`
  - `Status`

### Borrowers

- Primary key: `BorrowerId`
- Purpose: students, teachers, staff, and external borrowers
- Important columns:
  - `FirstName`
  - `LastName`
  - `BorrowerType`
  - `Email`
  - `ClassOrDepartment`
  - `IsActive`

### Loans

- Primary key: `LoanId`
- Foreign keys:
  - `AssetId -> Assets.AssetId`
  - `BorrowerId -> Borrowers.BorrowerId`
  - `IssuedByUserId -> Users.UserId`
- Purpose: tracks issued assets and return state
- Important columns:
  - `LoanDate`
  - `ExpectedReturnDate`
  - `ActualReturnDate`
  - `ReturnCondition`
  - `IsReturned`

Special rule:

- A filtered unique index allows only one active loan per asset.

### MaintenanceTickets

- Primary key: `TicketId`
- Foreign keys:
  - `AssetId -> Assets.AssetId`
  - `ReportedByUserId -> Users.UserId`
- Purpose: repair and servicing workflow
- Important columns:
  - `ProblemDescription`
  - `Priority`
  - `TicketStatus`
  - `OpenDate`
  - `ResolvedDate`
  - `RepairCost`
  - `ResolutionNotes`

### ActivityLog

- Primary key: `LogId`
- Foreign key: `UserId -> Users.UserId`
- Purpose: optional advanced audit trail for create, update, delete, login, return, and password actions

### AssetPhotos

- Primary key: `PhotoId`
- Foreign key: `AssetId -> Assets.AssetId`
- Purpose: optional advanced extension point for storing asset photo paths

## Constraints And Validation

- `Users.Role` limited to `Admin`, `Staff`, `Viewer`
- `Assets.Status` limited to:
  - `Available`
  - `Borrowed`
  - `In Maintenance`
  - `Damaged`
  - `Lost`
- `Borrowers.BorrowerType` limited to:
  - `Student`
  - `Teacher`
  - `Staff`
  - `External`
- `MaintenanceTickets.Priority` limited to:
  - `Low`
  - `Medium`
  - `High`
  - `Critical`
- `MaintenanceTickets.TicketStatus` limited to:
  - `Open`
  - `In Progress`
  - `Resolved`
  - `Cancelled`
- `Loans.ExpectedReturnDate >= Loans.LoanDate`
- `Assets.PurchasePrice >= 0`
- `MaintenanceTickets.RepairCost >= 0`

## Relationship Summary

- One category can have many assets.
- One borrower can have many loans over time.
- One asset can have many historical loans, but only one active loan at a time.
- One asset can have many maintenance tickets.
- One user can issue many loans and report many maintenance tickets.
- Activity log entries can be linked to a user and any business entity id.
