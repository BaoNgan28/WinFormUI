
create DATABASE ChatAppDB;
GO

USE ChatAppDB;
GO

-- =============================================
-- BẢNG 1: USERS (NGƯỜI DÙNG)
-- =============================================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    
    -- Thông tin đăng nhập
    Username NVARCHAR(50) UNIQUE, 
    PasswordHash CHAR(64), -- SHA256
    
    -- Đăng nhập Google/Email
    Email NVARCHAR(100) UNIQUE, 
    GoogleID NVARCHAR(100), 
    AuthProvider NVARCHAR(20) DEFAULT 'Local', -- 'Local' hoặc 'Google'
    
    -- Thông tin cá nhân
    FullName NVARCHAR(100),
    
    -- [QUAN TRỌNG] Lưu ảnh trực tiếp dưới dạng nhị phân
    AvatarData VARBINARY(MAX), 
    ImageCustom VARBINARY(MAX), 
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
GO

-- =============================================
-- BẢNG 2: USER SETTINGS (CÀI ĐẶT - 1:1)
-- =============================================
CREATE TABLE UserSettings (
    SettingID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT UNIQUE NOT NULL, 
    
    -- Token đặc thù (Ví dụ Hutech)
    TokenHutech NVARCHAR(MAX), 
    TokenHutechDaotao NVARCHAR(MAX), 
    -- Cấu hình giao diện
    ThemeMode NVARCHAR(20) DEFAULT 'Light', -- Light/Dark
    LanguageCode NVARCHAR(10) DEFAULT 'vi-VN',
    NotificationEnabled BIT DEFAULT 1,
    
    UpdatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Settings_User FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

-- =============================================
-- BẢNG 3: TODO TASKS (DANH SÁCH VIỆC CẦN LÀM - 1:N)
-- =============================================
CREATE TABLE TodoTasks (
    TaskID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL, 

    Category nvarchar(50) DEFAULT N'NULL',
    EstimateMinutes int,

    -- Nội dung
    TaskContent NVARCHAR(500) NOT NULL,
    
    -- Trạng thái (0: Chưa xong, 1: Xong)
    IsCompleted BIT DEFAULT 0,
    
    -- Thời gian
    CreatedAt DATETIME DEFAULT GETDATE(), -- Ngày tạo
    DueDate DATETIME,                     -- Hạn chót (Deadline)
    CompletedAt DATETIME,                 -- Thời điểm hoàn thành
    
    CONSTRAINT FK_Todo_User FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

-- =============================================
-- BẢNG 4: CHAT SESSIONS (PHIÊN CHAT - 1:N)
-- =============================================
CREATE TABLE ChatSessions (
    SessionID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    
    SessionTitle NVARCHAR(200) DEFAULT N'Cuộc trò chuyện mới',
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Session_User FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

-- =============================================
-- BẢNG 5: CHAT MESSAGES (TIN NHẮN - 1:N)
-- =============================================
CREATE TABLE ChatMessages (
    MessageID BIGINT PRIMARY KEY IDENTITY(1,1), 
    SessionID INT NOT NULL,
    
    -- Người gửi: 'User', 'AI' hoặc 'System'
    SenderRole NVARCHAR(10) NOT NULL CHECK (SenderRole IN ('User', 'AI', 'System')),
    
    Content NVARCHAR(MAX) NOT NULL, 
    Timestamp DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Message_Session FOREIGN KEY (SessionID) REFERENCES ChatSessions(SessionID) ON DELETE CASCADE
);
GO

-- =============================================
-- [TỰ ĐỘNG HÓA] TRIGGER CHO TODOLIST
-- Tự động cập nhật ngày hoàn thành khi đánh dấu xong
-- =============================================
CREATE TRIGGER trg_UpdateTodoCompletedAt
ON TodoTasks
AFTER UPDATE
AS
BEGIN
    -- Nếu cột IsCompleted chuyển từ 0 sang 1 (Hoàn thành) -> Cập nhật CompletedAt
    IF UPDATE(IsCompleted)
    BEGIN
        UPDATE t
        SET CompletedAt = GETDATE()
        FROM TodoTasks t
        INNER JOIN Inserted i ON t.TaskID = i.TaskID
        WHERE i.IsCompleted = 1;
        
        -- Nếu chuyển từ 1 về 0 (Bỏ hoàn thành) -> Xóa CompletedAt
        UPDATE t
        SET CompletedAt = NULL
        FROM TodoTasks t
        INNER JOIN Inserted i ON t.TaskID = i.TaskID
        WHERE i.IsCompleted = 0;
    END
END
GO

-- =============================================
-- DỮ LIỆU MẪU (TEST DATA)
-- =============================================
-- 1. Thêm User mẫu
INSERT INTO Users (Username, PasswordHash, Email, FullName, AvatarData)
VALUES ('admin', '5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8', 'admin@example.com', N'Quản Trị Viên', NULL);

-- Lấy ID user vừa tạo
DECLARE @NewUserID INT = SCOPE_IDENTITY();

-- 2. Thêm Setting mặc định
INSERT INTO UserSettings (UserID, ThemeMode) VALUES (@NewUserID, 'Dark');

-- 3. Thêm Việc cần làm mẫu
INSERT INTO TodoTasks (UserID, TaskContent, DueDate) 
VALUES 
(@NewUserID, N'Hoàn thành đồ án Database', DATEADD(DAY, 7, GETDATE())),
(@NewUserID, N'Đi mua cà phê', DATEADD(HOUR, 2, GETDATE()));

-- 4. Thêm Chat mẫu
INSERT INTO ChatSessions (UserID, SessionTitle) VALUES (@NewUserID, N'Hỏi về SQL Server');
DECLARE @SessionID INT = SCOPE_IDENTITY();

INSERT INTO ChatMessages (SessionID, SenderRole, Content) 
VALUES 
(@SessionID, 'User', N'Làm sao để tạo bảng trong SQL?'),
(@SessionID, 'AI', N'Bạn sử dụng câu lệnh CREATE TABLE nhé!');
GO

-- Kiểm tra kết quả
SELECT * FROM Users;
SELECT * FROM TodoTasks;