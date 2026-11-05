-- المفاتيح الخارجية. حذف Collection أو Screenshot يزيل سجلات الربط فقط (CASCADE على جداول الربط).
-- Screenshots -> Sources بلا CASCADE: لا يُحذف مصدر عنده صور بالخطأ.
USE RecallFrameDb;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Screenshots_Sources')
ALTER TABLE dbo.Screenshots ADD CONSTRAINT FK_Screenshots_Sources
    FOREIGN KEY (SourceId) REFERENCES dbo.ScreenshotSources (SourceId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ProcessingJobs_Screenshots')
ALTER TABLE dbo.ProcessingJobs ADD CONSTRAINT FK_ProcessingJobs_Screenshots
    FOREIGN KEY (ScreenshotId) REFERENCES dbo.Screenshots (ScreenshotId) ON DELETE CASCADE;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ScreenshotTags_Screenshots')
ALTER TABLE dbo.ScreenshotTags ADD CONSTRAINT FK_ScreenshotTags_Screenshots
    FOREIGN KEY (ScreenshotId) REFERENCES dbo.Screenshots (ScreenshotId) ON DELETE CASCADE;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ScreenshotTags_Tags')
ALTER TABLE dbo.ScreenshotTags ADD CONSTRAINT FK_ScreenshotTags_Tags
    FOREIGN KEY (TagId) REFERENCES dbo.Tags (TagId) ON DELETE CASCADE;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CollectionScreenshots_Collections')
ALTER TABLE dbo.CollectionScreenshots ADD CONSTRAINT FK_CollectionScreenshots_Collections
    FOREIGN KEY (CollectionId) REFERENCES dbo.Collections (CollectionId) ON DELETE CASCADE;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CollectionScreenshots_Screenshots')
ALTER TABLE dbo.CollectionScreenshots ADD CONSTRAINT FK_CollectionScreenshots_Screenshots
    FOREIGN KEY (ScreenshotId) REFERENCES dbo.Screenshots (ScreenshotId) ON DELETE CASCADE;
GO
