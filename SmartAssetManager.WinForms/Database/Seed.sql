IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, FullName, PasswordHash, Role, IsActive)
    VALUES ('admin', 'System Administrator', '100000.aCY32EWLya5ZmsatUPZLnQ==.8LzxKY06XR34KcG9qZWOONPJuiIAVBGaBdbtD/pL64o=', 'Admin', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'staff')
BEGIN
    INSERT INTO dbo.Users (Username, FullName, PasswordHash, Role, IsActive)
    VALUES ('staff', 'Library Staff', '100000.1Mrh8p18Gup6WB6/kSuBHg==.KaRmHOjJf4H5DYSgkz129ThojXRbujYEP4jb3oalbrE=', 'Staff', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'viewer')
BEGIN
    INSERT INTO dbo.Users (Username, FullName, PasswordHash, Role, IsActive)
    VALUES ('viewer', 'Report Viewer', '100000.vlLhtUowtUVeBf3F7mfuDg==.cc7ttqMXZAJbJ9RHcNuRNsZ8ud/wFaSOySFV/nRKYgQ=', 'Viewer', 1);
END
GO

MERGE dbo.Categories AS target
USING
(
    VALUES
        ('Laptop', 'Student and staff laptops'),
        ('Projector', 'Teaching room projectors'),
        ('Router', 'Networking routers'),
        ('Switch', 'Managed network switches'),
        ('Printer', 'Printing devices'),
        ('Camera', 'Media and event cameras'),
        ('Cable', 'Power and data cabling'),
        ('Lab Equipment', 'STEM and lab equipment')
) AS source (Name, Description)
ON target.Name = source.Name
WHEN NOT MATCHED THEN
    INSERT (Name, Description)
    VALUES (source.Name, source.Description);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Borrowers)
BEGIN
    INSERT INTO dbo.Borrowers (FirstName, LastName, BorrowerType, Email, Phone, ClassOrDepartment, IsActive)
    VALUES
        ('Emma', 'Johnson', 'Student', 'emma.johnson@school.edu', '555-0101', 'Grade 10A', 1),
        ('Liam', 'Smith', 'Student', 'liam.smith@school.edu', '555-0102', 'Grade 11B', 1),
        ('Olivia', 'Brown', 'Student', 'olivia.brown@school.edu', '555-0103', 'Grade 12C', 1),
        ('Noah', 'Davis', 'Student', 'noah.davis@school.edu', '555-0104', 'Grade 9A', 1),
        ('Ava', 'Wilson', 'Teacher', 'ava.wilson@school.edu', '555-0105', 'Science Department', 1),
        ('Ethan', 'Taylor', 'Teacher', 'ethan.taylor@school.edu', '555-0106', 'ICT Department', 1),
        ('Sophia', 'Anderson', 'Staff', 'sophia.anderson@school.edu', '555-0107', 'Library', 1),
        ('Mason', 'Thomas', 'Staff', 'mason.thomas@school.edu', '555-0108', 'Admin Office', 1),
        ('Isabella', 'Moore', 'External', 'isabella.moore@example.com', '555-0109', 'Community Outreach', 1),
        ('Lucas', 'Martin', 'Teacher', 'lucas.martin@school.edu', '555-0110', 'Media Studies', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Assets)
BEGIN
    INSERT INTO dbo.Assets (AssetName, CategoryId, SerialNumber, BarcodeValue, Brand, Model, PurchaseDate, PurchasePrice, Location, Status, Notes)
    VALUES
        ('Dell Latitude 5420', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Laptop'), 'SAM-LAP-001', 'SAM-LAP-001', 'Dell', 'Latitude 5420', '2023-01-12', 1150.00, 'ICT Store Room', 'Available', 'Ready for classroom loans'),
        ('HP ProBook 450', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Laptop'), 'SAM-LAP-002', 'SAM-LAP-002', 'HP', 'ProBook 450', '2023-03-04', 980.00, 'Library', 'Borrowed', 'Loaned to science department'),
        ('Lenovo ThinkPad E14', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Laptop'), 'SAM-LAP-003', 'SAM-LAP-003', 'Lenovo', 'ThinkPad E14', '2024-02-14', 1080.00, 'ICT Lab', 'Borrowed', 'Student robotics program'),
        ('Epson EB-X49', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Projector'), 'SAM-PRO-001', 'SAM-PRO-001', 'Epson', 'EB-X49', '2022-11-05', 640.00, 'Hall A', 'Available', 'Main hall projector'),
        ('BenQ MW550', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Projector'), 'SAM-PRO-002', 'SAM-PRO-002', 'BenQ', 'MW550', '2021-10-19', 590.00, 'Classroom B12', 'Borrowed', 'Booked for teacher training'),
        ('Cisco RV340', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Router'), 'SAM-ROU-001', 'SAM-ROU-001', 'Cisco', 'RV340', '2021-08-23', 480.00, 'Server Room', 'Available', 'Spare router'),
        ('TP-Link ER7206', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Router'), 'SAM-ROU-002', 'SAM-ROU-002', 'TP-Link', 'ER7206', '2024-01-17', 299.00, 'Networking Cabinet', 'In Maintenance', 'Intermittent connectivity'),
        ('Cisco CBS250-24T-4G', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Switch'), 'SAM-SWI-001', 'SAM-SWI-001', 'Cisco', 'CBS250', '2022-05-15', 710.00, 'Server Room', 'Available', 'Core switch reserve'),
        ('Netgear GS724T', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Switch'), 'SAM-SWI-002', 'SAM-SWI-002', 'Netgear', 'GS724T', '2020-06-09', 430.00, 'Lab 2', 'Damaged', 'Port failures reported'),
        ('Brother HL-L8360CDW', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Printer'), 'SAM-PRI-001', 'SAM-PRI-001', 'Brother', 'HL-L8360CDW', '2023-09-01', 525.00, 'Admin Office', 'Available', 'Color printer'),
        ('Canon EOS 250D', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Camera'), 'SAM-CAM-001', 'SAM-CAM-001', 'Canon', 'EOS 250D', '2024-03-21', 870.00, 'Media Lab', 'Borrowed', 'Photography club'),
        ('Sony Handycam CX405', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Camera'), 'SAM-CAM-002', 'SAM-CAM-002', 'Sony', 'CX405', '2022-12-11', 360.00, 'Media Lab', 'Available', 'Video kit'),
        ('CAT6 Cable Roll', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Cable'), 'SAM-CAB-001', 'SAM-CAB-001', 'Nexans', 'CAT6-305M', '2024-04-07', 160.00, 'Maintenance Store', 'Available', 'Stock item'),
        ('Digital Microscope', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Lab Equipment'), 'SAM-LAB-001', 'SAM-LAB-001', 'Celestron', '44308', '2023-11-30', 220.00, 'Science Lab', 'Borrowed', 'Biology lesson kit'),
        ('3D Printer', (SELECT CategoryId FROM dbo.Categories WHERE Name = 'Lab Equipment'), 'SAM-LAB-002', 'SAM-LAB-002', 'Creality', 'Ender-3 S1', '2023-07-26', 420.00, 'Innovation Lab', 'Lost', 'Inventory recount pending');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Loans)
BEGIN
    INSERT INTO dbo.Loans (AssetId, BorrowerId, IssuedByUserId, LoanDate, ExpectedReturnDate, ActualReturnDate, ReturnCondition, ReturnNotes, IsReturned)
    VALUES
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-LAP-002'), (SELECT BorrowerId FROM dbo.Borrowers WHERE Email = 'ava.wilson@school.edu'), (SELECT UserId FROM dbo.Users WHERE Username = 'staff'), '2026-05-08', '2026-05-20', NULL, NULL, '', 0),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-LAP-003'), (SELECT BorrowerId FROM dbo.Borrowers WHERE Email = 'emma.johnson@school.edu'), (SELECT UserId FROM dbo.Users WHERE Username = 'staff'), '2026-05-01', '2026-05-10', NULL, NULL, '', 0),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-PRO-002'), (SELECT BorrowerId FROM dbo.Borrowers WHERE Email = 'ethan.taylor@school.edu'), (SELECT UserId FROM dbo.Users WHERE Username = 'admin'), '2026-05-06', '2026-05-16', NULL, NULL, '', 0),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-CAM-001'), (SELECT BorrowerId FROM dbo.Borrowers WHERE Email = 'lucas.martin@school.edu'), (SELECT UserId FROM dbo.Users WHERE Username = 'staff'), '2026-05-02', '2026-05-18', NULL, NULL, '', 0),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-LAB-001'), (SELECT BorrowerId FROM dbo.Borrowers WHERE Email = 'olivia.brown@school.edu'), (SELECT UserId FROM dbo.Users WHERE Username = 'admin'), '2026-04-20', '2026-04-27', NULL, NULL, '', 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MaintenanceTickets)
BEGIN
    INSERT INTO dbo.MaintenanceTickets (AssetId, ReportedByUserId, ProblemDescription, Priority, TicketStatus, OpenDate, ResolvedDate, RepairCost, ResolutionNotes)
    VALUES
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-ROU-002'), (SELECT UserId FROM dbo.Users WHERE Username = 'staff'), 'Frequent network dropouts during morning classes.', 'High', 'Open', '2026-05-11', NULL, 0, ''),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-SWI-002'), (SELECT UserId FROM dbo.Users WHERE Username = 'admin'), 'Multiple ports stop responding after heavy use.', 'Critical', 'In Progress', '2026-05-07', NULL, 65.00, 'Awaiting replacement fan and port board diagnostics.'),
        ((SELECT AssetId FROM dbo.Assets WHERE SerialNumber = 'SAM-PRO-001'), (SELECT UserId FROM dbo.Users WHERE Username = 'staff'), 'Lamp replaced and focus recalibrated.', 'Medium', 'Resolved', '2026-04-10', '2026-04-14', 120.00, 'Returned to service after maintenance.');
END
GO
