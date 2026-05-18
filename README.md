# Smart Asset Manager

Smart Asset Manager is a C# Windows Forms application for tracking school assets, borrower records, loans, returns, maintenance tickets, reports, and user access. It is designed as a demo-ready school inventory system backed by SQL Server LocalDB and built with ADO.NET.

## Technologies

- C# with Windows Forms
- .NET 8 Windows Desktop
- SQL Server LocalDB
- ADO.NET with `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, and `DataTable`
- Visual Studio Community compatible solution: `SmartAssetManager.sln`

## Project Structure

```text
SmartAssetManager.sln
SmartAssetManager.WinForms/
  Forms/
  Models/
  Services/
  Data/
  Database/
  Utils/
```

## Core Features

- Secure login with hashed demo passwords
- Role-based access for `Admin`, `Staff`, and `Viewer`
- Dashboard with statistics cards for:
  - Total Assets
  - Available
  - Borrowed
  - Maintenance
  - Damaged
  - Overdue
- Asset management with search, filtering, validation, and status tracking
- Category management with duplicate prevention
- Borrower management for students, teachers, staff, and externals
- Loan issuing workflow with availability checks
- Return workflow with automatic asset status updates
- Maintenance ticket tracking with priorities, statuses, and repair cost logging
- Reports for asset status, overdue loans, category counts, and maintenance summaries
- CSV export for report data
- User administration and password change support
- Database backup utility for admin users
- Activity logging for major actions

## Database Design

Database name: `SmartAssetManagerDB`

Main tables:

- `Users`
- `Categories`
- `Assets`
- `Borrowers`
- `Loans`
- `MaintenanceTickets`
- `ActivityLog`
- `AssetPhotos`

See [DATABASE.md](/C:/Users/Admin/source/repos/smart-asset-manager/DATABASE.md) for table, primary key, and foreign key details.

## Demo Accounts

- `admin / admin123`
- `staff / staff123`
- `viewer / viewer123`

## How To Run

1. Open [SmartAssetManager.sln](/C:/Users/Admin/source/repos/smart-asset-manager/SmartAssetManager.sln) in Visual Studio Community.
2. Set `SmartAssetManager.WinForms` as the startup project if Visual Studio does not do it automatically.
3. Press `F5`.
4. On first startup, the app creates or updates `SmartAssetManagerDB` using:
   - [Schema.sql](/C:/Users/Admin/source/repos/smart-asset-manager/SmartAssetManager.WinForms/Database/Schema.sql)
   - [Seed.sql](/C:/Users/Admin/source/repos/smart-asset-manager/SmartAssetManager.WinForms/Database/Seed.sql)
5. Sign in with one of the demo accounts and follow the main workflow:
   - Login
   - Dashboard
   - Add Asset
   - Add Borrower
   - Issue Loan
   - Return Asset
   - Create or manage Maintenance
   - Review Reports

## Validation Highlights

- Empty username and password blocked at login
- Duplicate serial numbers blocked
- Duplicate category names blocked
- Invalid email addresses blocked
- Purchase date cannot be in the future
- Negative repair costs blocked
- Expected return date cannot be before loan date
- Unavailable assets cannot be loaned
- Non-borrowed assets cannot be returned

## Screenshots

- `Screenshot 1:` Login screen placeholder
- `Screenshot 2:` Dashboard with stat cards placeholder
- `Screenshot 3:` Assets management placeholder
- `Screenshot 4:` Loan and return workflow placeholder
- `Screenshot 5:` Reports and charts placeholder

## Testing

Manual test coverage is documented in [TESTING.md](/C:/Users/Admin/source/repos/smart-asset-manager/TESTING.md). It includes more than 15 focused test cases covering login, CRUD, validation, loan/return flow, maintenance, reports, and backup.

## AI Usage Log

Sample AI-assisted development notes are documented in [AI_USAGE_LOG.md](/C:/Users/Admin/source/repos/smart-asset-manager/AI_USAGE_LOG.md).

## Live Presentation Notes

Recommended demo flow:

1. Log in as `admin`.
2. Show the dashboard cards and active loan summary.
3. Open Assets and add a new asset with a barcode value.
4. Open Borrowers and add a new borrower.
5. Open Loans and issue an available asset.
6. Open Returns and return the asset as `Needs Service`.
7. Open Maintenance and show the newly created ticket.
8. Open Reports and export a report to CSV.
9. Open Users or Settings to show admin-only features such as backups and password management.
