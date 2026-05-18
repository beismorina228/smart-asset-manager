# Testing

The following manual test cases were prepared for Smart Asset Manager.

| ID | Area | Test Case | Expected Result | Actual Result | Pass / Fail |
|---|---|---|---|---|---|
| TC-01 | Login | Attempt login with empty username and password | Validation message is shown and login is blocked | `To be recorded during demo` | `TBD` |
| TC-02 | Login | Login with `admin / admin123` | Admin reaches dashboard successfully | `To be recorded during demo` | `TBD` |
| TC-03 | Login | Login with `staff / staff123` | Staff reaches dashboard and admin-only items are hidden | `To be recorded during demo` | `TBD` |
| TC-04 | Login | Login with invalid password | Authentication fails with warning | `To be recorded during demo` | `TBD` |
| TC-05 | Assets | Add a new asset with valid details | Asset is saved and appears in the grid | `To be recorded during demo` | `TBD` |
| TC-06 | Assets | Add a second asset with the same serial number | Save is blocked with duplicate serial validation | `To be recorded during demo` | `TBD` |
| TC-07 | Assets | Enter a future purchase date | Save is blocked with date validation | `To be recorded during demo` | `TBD` |
| TC-08 | Categories | Add a duplicate category name | Save is blocked with duplicate category validation | `To be recorded during demo` | `TBD` |
| TC-09 | Borrowers | Add borrower with invalid email | Save is blocked with email validation | `To be recorded during demo` | `TBD` |
| TC-10 | Loans | Issue a loan for an available asset | Loan record is created and asset status changes to `Borrowed` | `To be recorded during demo` | `TBD` |
| TC-11 | Loans | Try to loan an already borrowed asset | Action is blocked by business rule | `To be recorded during demo` | `TBD` |
| TC-12 | Returns | Return a borrowed asset with condition `Good` | Loan closes and asset status changes to `Available` | `To be recorded during demo` | `TBD` |
| TC-13 | Returns | Return a borrowed asset with condition `Damaged` | Loan closes and asset status changes to `Damaged` | `To be recorded during demo` | `TBD` |
| TC-14 | Returns | Return a borrowed asset with condition `Needs Service` | Loan closes, asset status changes to `In Maintenance`, and maintenance ticket is created | `To be recorded during demo` | `TBD` |
| TC-15 | Maintenance | Add maintenance ticket with negative repair cost | Save is blocked with validation | `To be recorded during demo` | `TBD` |
| TC-16 | Maintenance | Mark ticket as `Resolved` | Ticket updates and linked asset status returns to `Available` | `To be recorded during demo` | `TBD` |
| TC-17 | Reports | Load `Assets by category` report | Grid loads grouped data and chart renders | `To be recorded during demo` | `TBD` |
| TC-18 | Reports | Export current report to CSV | CSV file is generated successfully | `To be recorded during demo` | `TBD` |
| TC-19 | Users | Add a new viewer user as admin | User record is created with hashed password | `To be recorded during demo` | `TBD` |
| TC-20 | Settings | Change password with wrong current password | Change is blocked with error message | `To be recorded during demo` | `TBD` |
| TC-21 | Settings | Run admin backup utility | Timestamped `.bak` file is created in backup folder | `To be recorded during demo` | `TBD` |
| TC-22 | Dashboard | View dashboard after seed load | Statistic cards, active loans, category summary, and maintenance summary display data | `To be recorded during demo` | `TBD` |

## Suggested Demo Regression Pass

1. Start the app with `F5`.
2. Login as `admin`.
3. Create one asset and one borrower.
4. Issue a loan.
5. Return it as `Needs Service`.
6. Open Maintenance and confirm the new ticket.
7. Open Reports and export a CSV.
8. Change a password from Settings.
