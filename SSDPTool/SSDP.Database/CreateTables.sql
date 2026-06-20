
-- ============================================
-- CREATE SCHEMA
-- ============================================
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'SSDP')
BEGIN
    EXEC('CREATE SCHEMA SSDP');
END
GO

-- ============================================
-- 1. OpsTower_Master
-- ============================================
IF OBJECT_ID('SSDP.OpsTower_Master', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.OpsTower_Master (
    Tower_ID INT IDENTITY(1,1) PRIMARY KEY,
    Tower_Name NVARCHAR(200) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME
);
END
GO

-- ============================================
-- 2. Feature_Category
-- ============================================
IF OBJECT_ID('SSDP.Feature_Category', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Feature_Category (
    Category_ID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(200) NOT NULL,
    Tower_ID INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_Category_Tower FOREIGN KEY (Tower_ID)
        REFERENCES SSDP.OpsTower_Master(Tower_ID)
);
END
GO

-- ============================================
-- 3. Users
-- ============================================
IF OBJECT_ID('SSDP.Users', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(200),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME
);
END
GO

-- ============================================
-- 4. Role_Master
-- ============================================
IF OBJECT_ID('SSDP.Role_Master', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Role_Master (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME
);
END
GO

INSERT INTO SSDP.Role_Master (RoleName, IsActive, CreatedBy)
VALUES 
('Super User', 1, SYSTEM_USER),
('Standard User', 1, SYSTEM_USER),
('Manager', 1, SYSTEM_USER);
GO

-- ============================================
-- 5. UserRole
-- ============================================
IF OBJECT_ID('SSDP.UserRole', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.UserRole (
    UserRoleID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    RoleID INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_UserRole_User FOREIGN KEY (UserID) REFERENCES SSDP.Users(UserID),
    CONSTRAINT FK_UserRole_Role FOREIGN KEY (RoleID) REFERENCES SSDP.Role_Master(RoleID)
);
END
GO

-- ============================================
-- 6. UserAccess
-- ============================================
IF OBJECT_ID('SSDP.UserAccess', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.UserAccess (
    UserAccessID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    Category_ID INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_UserAccess_User FOREIGN KEY (UserID) REFERENCES SSDP.Users(UserID),
    CONSTRAINT FK_UserAccess_Category FOREIGN KEY (Category_ID) REFERENCES SSDP.Feature_Category(Category_ID)
);
END
GO

-- ============================================
-- 7. Tokens
-- ============================================
IF OBJECT_ID('SSDP.Tokens', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Tokens (
    TokenID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    UserToken NVARCHAR(MAX),
    RenewalTokenKey NVARCHAR(200),
    ExpiryTime DATETIME,
    SystemIP NVARCHAR(50),
    Browser NVARCHAR(200),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_Token_User FOREIGN KEY (UserID) REFERENCES SSDP.Users(UserID)
);
END
GO

-- ============================================
-- 8. UserLogin_Audit
-- ============================================
IF OBJECT_ID('SSDP.UserLogin_Audit', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.UserLogin_Audit (
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    RoleName NVARCHAR(100),
    LoginInTime DATETIME,
    SystemIP NVARCHAR(50),
    Browser NVARCHAR(200),
    LogoutTime DATETIME,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_Login_User FOREIGN KEY (UserID) REFERENCES SSDP.Users(UserID)
);
END
GO

-- ============================================
-- 9. Category_Template
-- ============================================
IF OBJECT_ID('SSDP.Category_Template', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Template (
    Template_ID INT IDENTITY(1,1) PRIMARY KEY,
    Template_Name NVARCHAR(200),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME
);
END
GO

-- ============================================
-- 10. Category_Template_Columns
-- ============================================
IF OBJECT_ID('SSDP.Category_Template_Columns', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Template_Columns (
    Column_ID INT IDENTITY(1,1) PRIMARY KEY,
    Column_Name NVARCHAR(200),
    Template_ID INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_TemplateColumn_Template FOREIGN KEY (Template_ID)
        REFERENCES SSDP.Category_Template(Template_ID)
);
END
GO

-- ============================================
-- 11. Category_Template_Mapping
-- ============================================
IF OBJECT_ID('SSDP.Category_Template_Mapping', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Template_Mapping (
    Template_Mapping_ID INT IDENTITY(1,1) PRIMARY KEY,
    Template_ID INT,
    Category_ID INT,
    Template_Path NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_TemplateMap_Template FOREIGN KEY (Template_ID)
        REFERENCES SSDP.Category_Template(Template_ID),
    CONSTRAINT FK_TemplateMap_Category FOREIGN KEY (Category_ID)
        REFERENCES SSDP.Feature_Category(Category_ID)
);
END
GO

-- ============================================
-- 12. Category_Submission_Request
-- ============================================
IF OBJECT_ID('SSDP.Category_Submission_Request', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Submission_Request (
    Request_ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Category_ID INT,
    CreatedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME(),
    ModifiedBy NVARCHAR(100),
    ModifiedDate DATETIME,
    CONSTRAINT FK_Request_Category FOREIGN KEY (Category_ID)
        REFERENCES SSDP.Feature_Category(Category_ID)
);
END
GO

-- ============================================
-- 13. Status Master
-- ============================================
IF OBJECT_ID('SSDP.Category_Submission_Request_Status_Master', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Submission_Request_Status_Master (
    Status_ID INT IDENTITY(1,1) PRIMARY KEY,
    Status_Name NVARCHAR(100),
    IsActive BIT NOT NULL DEFAULT 1
);
END
GO

INSERT INTO SSDP.Category_Submission_Request_Status_Master (Status_Name, IsActive)
VALUES 
('Submitted', 1),
('Approval', 1),
('Approved', 1),
('Completed', 1);
GO

-- ============================================
-- 14. Transactions
-- ============================================
IF OBJECT_ID('SSDP.Category_Submission_Request_Transactions', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Submission_Request_Transactions (
    Request_Transaction_ID INT IDENTITY(1,1) PRIMARY KEY,
    Request_ID UNIQUEIDENTIFIER,
    Column_ID INT,
    Original_Value NVARCHAR(MAX),
    Requested_Value NVARCHAR(MAX),
    Status_ID INT,
    Record_ID INT,
    CONSTRAINT FK_Transaction_Request FOREIGN KEY (Request_ID)
        REFERENCES SSDP.Category_Submission_Request(Request_ID),
    CONSTRAINT FK_Transaction_Status FOREIGN KEY (Status_ID)
        REFERENCES SSDP.Category_Submission_Request_Status_Master(Status_ID),
    CONSTRAINT FK_Transaction_Column FOREIGN KEY (Column_ID)
        REFERENCES SSDP.Category_Template_Columns(Column_ID)
);
END
GO

-- ============================================
-- 15. Request Audit
-- ============================================
IF OBJECT_ID('SSDP.Category_Submission_Request_Audit', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Submission_Request_Audit (
    Request_Audit_ID INT IDENTITY(1,1) PRIMARY KEY,
    Request_ID UNIQUEIDENTIFIER,
    Request_Details NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT SYSUTCDATETIME()
);
END
GO

-- ============================================
-- 16. Execution Master
-- ============================================
IF OBJECT_ID('SSDP.Category_Request_Execution_Master', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Request_Execution_Master (
    Execution_Master_ID INT IDENTITY(1,1) PRIMARY KEY,
    Category_ID INT,
    Status_ID INT,
    Database_Name NVARCHAR(200),
    ServerName NVARCHAR(200),
    StoreProcedureName NVARCHAR(200),
    Parameters NVARCHAR(MAX),
    IsActive BIT NOT NULL DEFAULT 1
);
END
GO

-- ============================================
-- 17. Execution
-- ============================================
IF OBJECT_ID('SSDP.Category_Request_Execution', 'U') IS NULL
BEGIN
CREATE TABLE SSDP.Category_Request_Execution (
    Execution_ID INT IDENTITY(1,1) PRIMARY KEY,
    Execution_Master_ID INT,
    Status_ID INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Execution_Master FOREIGN KEY (Execution_Master_ID)
        REFERENCES SSDP.Category_Request_Execution_Master(Execution_Master_ID)
);
END
GO

-- ============================================
-- INDEXES
-- ============================================
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_UserRole_UserID'
)
CREATE INDEX IX_UserRole_UserID ON SSDP.UserRole(UserID);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_UserAccess_UserID'
)
CREATE INDEX IX_UserAccess_UserID ON SSDP.UserAccess(UserID);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_Request_Category'
)
CREATE INDEX IX_Request_Category ON SSDP.Category_Submission_Request(Category_ID);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_RequestTrans_RequestID'
)
CREATE INDEX IX_RequestTrans_RequestID ON SSDP.Category_Submission_Request_Transactions(Request_ID);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_RequestTrans_ColumnID'
)
CREATE INDEX IX_RequestTrans_ColumnID ON SSDP.Category_Submission_Request_Transactions(Column_ID);
GO
