SET QUOTED_IDENTIFIER ON;
GO

USE RecallFrameDb;
GO

-- Clean existing seed data
DELETE FROM dbo.ScreenshotTags;
DELETE FROM dbo.Screenshots;
DELETE FROM dbo.Tags;
DELETE FROM dbo.ScreenshotSources;

-- 1. Screenshot Source
INSERT INTO dbo.ScreenshotSources (FolderPath, MonitorEnabled, IncludeSubfolders)
VALUES (N'E:\RecallFrame_Sync_Test', 1, 0);

DECLARE @SourceId INT = SCOPE_IDENTITY();

-- 2. English Tags
INSERT INTO dbo.Tags (Name) VALUES (N'Work');
DECLARE @TagWork INT = SCOPE_IDENTITY();

INSERT INTO dbo.Tags (Name) VALUES (N'Development');
DECLARE @TagDev INT = SCOPE_IDENTITY();

INSERT INTO dbo.Tags (Name) VALUES (N'Testing');
DECLARE @TagTesting INT = SCOPE_IDENTITY();

INSERT INTO dbo.Tags (Name) VALUES (N'Database');
DECLARE @TagDb INT = SCOPE_IDENTITY();

INSERT INTO dbo.Tags (Name) VALUES (N'Invoices');
DECLARE @TagInvoice INT = SCOPE_IDENTITY();

-- 3. English Screenshots (Matching UI demo from screenshots)
-- Screenshot 1: test4
INSERT INTO dbo.Screenshots 
    (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
VALUES 
    (@SourceId, 
     N'E:\RecallFrame_Sync_Test\test4.png', 
     N'test4.png', 
     N'test4', 
     N'RecallFrame Workspace Processing Status. Local OCR jobs from your monitored screenshot folders. Status: 3 Pending, 0 Completed, 0 Failed.', 
     N'Application dashboard showing OCR processing queue metrics and monitored folder status.', 
     N'Completed', 1, '2026-11-06 22:38:00', '2026-11-06 22:38:00', 245000, 1920, 1080);
DECLARE @IdTest4 INT = SCOPE_IDENTITY();

-- Screenshot 2: retry_test
INSERT INTO dbo.Screenshots 
    (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
VALUES 
    (@SourceId, 
     N'E:\RecallFrame_Sync_Test\retry_test.png', 
     N'retry_test.png', 
     N'retry_test', 
     N'Retry moves a failed job to Pending. OCR requires a connected processing worker. Queue item retry_test.png added at 2026-11-06 22:03.', 
     N'Job retry inspection interface testing background queue worker recovery.', 
     N'Completed', 0, '2026-11-06 22:03:00', '2026-11-06 22:03:00', 198000, 1920, 1080);
DECLARE @IdRetryTest INT = SCOPE_IDENTITY();

-- Screenshot 3: test2
INSERT INTO dbo.Screenshots 
    (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
VALUES 
    (@SourceId, 
     N'E:\RecallFrame_Sync_Test\test2.png', 
     N'test2.png', 
     N'test2', 
     N'SQL Server Database Schema: Screenshots table with Primary Key ScreenshotId, ProcessingJobs foreign key, ScreenshotTags and Collections.', 
     N'Relational database architecture diagram defining data entities and indexes.', 
     N'Completed', 1, '2026-11-06 21:43:00', '2026-11-06 21:43:00', 312000, 1920, 1080);
DECLARE @IdTest2 INT = SCOPE_IDENTITY();

-- Screenshot 4: test
INSERT INTO dbo.Screenshots 
    (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
VALUES 
    (@SourceId, 
     N'E:\RecallFrame_Sync_Test\test.png', 
     N'test.png', 
     N'test', 
     N'Screenshot Sources: Choose where RecallFrame discovers and processes your screenshots. Automatic monitoring enabled.', 
     N'Folder configuration view for automatic file system watcher discovery.', 
     N'Completed', 0, '2026-11-06 20:44:00', '2026-11-06 20:44:00', 184000, 1920, 1080);
DECLARE @IdTest INT = SCOPE_IDENTITY();

-- Screenshot 5: Cloud Hosting Invoice
INSERT INTO dbo.Screenshots 
    (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
VALUES 
    (@SourceId, 
     N'E:\RecallFrame_Sync_Test\invoice_march.png', 
     N'invoice_march.png', 
     N'Cloud Hosting Invoice', 
     N'INVOICE #98234 - Cloud Infrastructure & Database Services. Total Amount Due: $140.50 USD. Billing period: March 2026.', 
     N'Official cloud services receipt for server hosting, storage, and SQL database bandwidth.', 
     N'Completed', 1, '2026-11-05 14:20:00', '2026-11-05 14:20:00', 165000, 1280, 720);
DECLARE @IdInvoice INT = SCOPE_IDENTITY();

-- 4. Tag Mappings
INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdTest4, @TagTesting);
INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdTest4, @TagWork);

INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdRetryTest, @TagTesting);
INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdRetryTest, @TagDev);

INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdTest2, @TagDb);
INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdTest2, @TagDev);

INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdTest, @TagWork);

INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdInvoice, @TagInvoice);
INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId) VALUES (@IdInvoice, @TagWork);

GO
