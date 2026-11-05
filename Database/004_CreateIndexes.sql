-- الفهارس. إن شغّلتِه بـ sqlcmd أضيفي -I (QUOTED_IDENTIFIER مطلوب للفهارس المفلترة).
SET QUOTED_IDENTIFIER ON;
GO
USE RecallFrameDb;
GO

-- منع تكرار الصورة (مسار موحّد)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Screenshots_FilePath')
CREATE UNIQUE INDEX UX_Screenshots_FilePath ON dbo.Screenshots (FilePath);

-- Home: آخر الصور
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Screenshots_AddedAt')
CREATE INDEX IX_Screenshots_AddedAt ON dbo.Screenshots (AddedAt DESC);

-- Favorites
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Screenshots_Favorite')
CREATE INDEX IX_Screenshots_Favorite ON dbo.Screenshots (ScreenshotId) WHERE IsFavorite = 1;

-- منع أكثر من Job نشط للصورة نفسها (يحمي Scan Now وتكرار أحداث FileSystemWatcher)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ProcessingJobs_ActivePerScreenshot')
CREATE UNIQUE INDEX UX_ProcessingJobs_ActivePerScreenshot ON dbo.ProcessingJobs (ScreenshotId)
    WHERE Status IN (N'Pending', N'Processing');

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ScreenshotTags_TagId')
CREATE INDEX IX_ScreenshotTags_TagId ON dbo.ScreenshotTags (TagId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CollectionScreenshots_ScreenshotId')
CREATE INDEX IX_CollectionScreenshots_ScreenshotId ON dbo.CollectionScreenshots (ScreenshotId);
GO
