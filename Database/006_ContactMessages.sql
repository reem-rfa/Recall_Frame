-- رسائل "Contact Us" (Help > Contact Us...). آمن للتكرار.
USE RecallFrameDb;
GO

IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NULL
CREATE TABLE dbo.ContactMessages (
    MessageId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContactMessages PRIMARY KEY,
    FullName     NVARCHAR(100)  NOT NULL,
    Email        NVARCHAR(254)  NOT NULL,
    Phone        NVARCHAR(20)   NOT NULL,           -- +966 5X XXX XXXX
    MessageType  NVARCHAR(30)   NOT NULL
                 CONSTRAINT CK_ContactMessages_Type CHECK (MessageType IN
                     (N'Bug Report', N'Feature Request', N'OCR/AI Issue', N'General Question')),
    Priority     NVARCHAR(10)   NOT NULL CONSTRAINT DF_ContactMessages_Priority DEFAULT N'Normal'
                 CONSTRAINT CK_ContactMessages_Priority CHECK (Priority IN (N'Low', N'Normal', N'High')),
    IssueDate    DATE           NULL,               -- فقط لـ Bug Report و OCR/AI Issue
    Subject      NVARCHAR(150)  NOT NULL
                 CONSTRAINT CK_ContactMessages_Subject CHECK (LEN(Subject) >= 5),
    Body         NVARCHAR(2000) NOT NULL
                 CONSTRAINT CK_ContactMessages_Body CHECK (LEN(Body) >= 20),
    Status       NVARCHAR(10)   NOT NULL CONSTRAINT DF_ContactMessages_Status DEFAULT N'New'
                 CONSTRAINT CK_ContactMessages_Status CHECK (Status IN (N'New', N'Resolved')),
    CreatedAt    DATETIME2      NOT NULL CONSTRAINT DF_ContactMessages_CreatedAt DEFAULT SYSDATETIME()
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ContactMessages_CreatedAt')
CREATE INDEX IX_ContactMessages_CreatedAt ON dbo.ContactMessages (CreatedAt DESC);
GO
