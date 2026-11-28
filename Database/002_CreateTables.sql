-- الجداول فقط؛ العلاقات في 003. نصوص Unicode (NVARCHAR) لدعم العربية. آمن للتكرار.
USE RecallFrameDb;
GO

IF OBJECT_ID(N'dbo.ScreenshotSources', N'U') IS NULL
CREATE TABLE dbo.ScreenshotSources (
    SourceId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ScreenshotSources PRIMARY KEY,
    FolderPath        NVARCHAR(450) NOT NULL,
    MonitorEnabled    BIT NOT NULL CONSTRAINT DF_Sources_MonitorEnabled DEFAULT 1,
    IncludeSubfolders BIT NOT NULL CONSTRAINT DF_Sources_IncludeSubfolders DEFAULT 0
);

IF OBJECT_ID(N'dbo.Screenshots', N'U') IS NULL
CREATE TABLE dbo.Screenshots (
    ScreenshotId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Screenshots PRIMARY KEY,
    SourceId      INT NOT NULL,
    FilePath      NVARCHAR(450) NOT NULL,           -- 450 حد الفهرس UNIQUE
    FileName      NVARCHAR(260) NOT NULL,
    Title         NVARCHAR(200) NOT NULL,
    OcrText       NVARCHAR(MAX) NULL,               -- NULL = لم يُعالَج، N'' = بلا نص
    AiDescription NVARCHAR(MAX) NULL,               -- المصدر الوحيد للوصف (بدون جدول AiDescriptions)
    OcrStatus     NVARCHAR(20) NOT NULL CONSTRAINT DF_Screenshots_OcrStatus DEFAULT N'Pending'
                  CONSTRAINT CK_Screenshots_OcrStatus CHECK (OcrStatus IN (N'Pending', N'Processing', N'Completed', N'Failed')),
    IsFavorite    BIT NOT NULL CONSTRAINT DF_Screenshots_IsFavorite DEFAULT 0,
    CapturedAt    DATETIME2 NOT NULL,
    AddedAt       DATETIME2 NOT NULL CONSTRAINT DF_Screenshots_AddedAt DEFAULT SYSDATETIME(),
    FileSize      BIGINT NOT NULL CONSTRAINT DF_Screenshots_FileSize DEFAULT 0,
    Width         INT NOT NULL CONSTRAINT DF_Screenshots_Width DEFAULT 0,
    Height        INT NOT NULL CONSTRAINT DF_Screenshots_Height DEFAULT 0
);

IF OBJECT_ID(N'dbo.ProcessingJobs', N'U') IS NULL
CREATE TABLE dbo.ProcessingJobs (
    JobId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProcessingJobs PRIMARY KEY,
    ScreenshotId INT NOT NULL,
    Status       NVARCHAR(20) NOT NULL CONSTRAINT DF_Jobs_Status DEFAULT N'Pending'
                 CONSTRAINT CK_Jobs_Status CHECK (Status IN (N'Pending', N'Processing', N'Completed', N'Failed')),
    CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_Jobs_CreatedAt DEFAULT SYSDATETIME(),
    StartedAt    DATETIME2 NULL,                    -- وقت بدء آخر محاولة OCR
    CompletedAt  DATETIME2 NULL,
    AttemptCount INT NOT NULL CONSTRAINT DF_ProcessingJobs_AttemptCount DEFAULT 0,
    ErrorMessage NVARCHAR(2000) NULL
);

-- ترقية قواعد أُنشئت بنسخة أقدم من هذا السكربت (بدون StartedAt / AttemptCount).
IF COL_LENGTH(N'dbo.ProcessingJobs', N'StartedAt') IS NULL
    ALTER TABLE dbo.ProcessingJobs ADD StartedAt DATETIME2 NULL;

IF COL_LENGTH(N'dbo.ProcessingJobs', N'AttemptCount') IS NULL
    ALTER TABLE dbo.ProcessingJobs ADD AttemptCount INT NOT NULL
        CONSTRAINT DF_ProcessingJobs_AttemptCount DEFAULT 0;

IF OBJECT_ID(N'dbo.Tags', N'U') IS NULL
CREATE TABLE dbo.Tags (
    TagId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tags PRIMARY KEY,
    Name  NVARCHAR(50) NOT NULL CONSTRAINT UQ_Tags_Name UNIQUE
          CONSTRAINT CK_Tags_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

IF OBJECT_ID(N'dbo.ScreenshotTags', N'U') IS NULL
CREATE TABLE dbo.ScreenshotTags (
    ScreenshotId INT NOT NULL,
    TagId        INT NOT NULL,
    CONSTRAINT PK_ScreenshotTags PRIMARY KEY (ScreenshotId, TagId)
);

IF OBJECT_ID(N'dbo.Collections', N'U') IS NULL
CREATE TABLE dbo.Collections (
    CollectionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Collections PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL CONSTRAINT UQ_Collections_Name UNIQUE
                 CONSTRAINT CK_Collections_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

IF OBJECT_ID(N'dbo.CollectionScreenshots', N'U') IS NULL
CREATE TABLE dbo.CollectionScreenshots (
    CollectionId INT NOT NULL,
    ScreenshotId INT NOT NULL,
    CONSTRAINT PK_CollectionScreenshots PRIMARY KEY (CollectionId, ScreenshotId)
);
GO
