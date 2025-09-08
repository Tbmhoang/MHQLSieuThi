-- Tạo Database
CREATE DATABASE WinmartDB;
GO
USE WinmartDB;
GO

-- Bảng Users
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    Password NVARCHAR(50),
    FullName NVARCHAR(100)
);

-- Bảng Categories
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100)
);

-- Bảng Products
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100),
    Price DECIMAL(18,2),
    Quantity INT,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID)
);

-- Bảng Orders
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    OrderDate DATETIME DEFAULT GETDATE(),
    Quantity INT
);

-- Dữ liệu mẫu Users
INSERT INTO Users (Username, Password, FullName) VALUES
('admin', '123', 'Quản trị viên'),
('user1', '123', 'Nguyễn Văn A');

-- Dữ liệu mẫu Categories
INSERT INTO Categories (CategoryName) VALUES
(N'Thực phẩm'),
(N'Đồ uống'),
(N'Gia dụng');

-- Dữ liệu mẫu Products
INSERT INTO Products (ProductName, Price, Quantity, CategoryID) VALUES
(N'Gạo ST25', 20000, 50, 1),
(N'CocaCola lon', 10000, 100, 2),
(N'Nồi cơm điện', 500000, 20, 3);
