-- =========================================================
-- Скрипт создания базы данных универсальной системы учёта
-- Подходит для магазина (обувь/одежда/электроника) и пункта выдачи
-- СУБД: Microsoft SQL Server 2017+
-- Нормализация: 3НФ, ссылочная целостность через FK
-- =========================================================

IF DB_ID('ShopDB') IS NOT NULL
BEGIN
    ALTER DATABASE ShopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ShopDB;
END
GO

CREATE DATABASE ShopDB;
GO

USE ShopDB;
GO

-- =========================================================
-- Таблица ролей пользователей
-- =========================================================
CREATE TABLE Roles
(
    RoleId   INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Таблица пользователей
-- =========================================================
CREATE TABLE Users
(
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Login     NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    FullName  NVARCHAR(150) NOT NULL,
    RoleId    INT           NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO

-- =========================================================
-- Категории товаров (редактируются из приложения)
-- =========================================================
CREATE TABLE Categories
(
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Производители (редактируются из приложения)
-- =========================================================
CREATE TABLE Manufacturers
(
    ManufacturerId   INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Поставщики (редактируются из приложения)
-- =========================================================
CREATE TABLE Suppliers
(
    SupplierId   INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Единицы измерения (редактируются из приложения)
-- =========================================================
CREATE TABLE Units
(
    UnitId   INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(30) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Товары (универсальный каталог)
-- =========================================================
CREATE TABLE Products
(
    ProductId       INT IDENTITY(1,1) PRIMARY KEY,
    ProductName     NVARCHAR(200)  NOT NULL,
    Description     NVARCHAR(1000) NULL,
    CategoryId      INT            NOT NULL,
    ManufacturerId  INT            NOT NULL,
    SupplierId      INT            NOT NULL,
    UnitId          INT            NOT NULL,
    Price           DECIMAL(10,2)  NOT NULL CHECK (Price >= 0),
    Quantity        INT            NOT NULL CHECK (Quantity >= 0),
    Discount        INT            NOT NULL DEFAULT 0 CHECK (Discount BETWEEN 0 AND 100),
    ImagePath       NVARCHAR(300)  NULL,
    CONSTRAINT FK_Products_Categories    FOREIGN KEY (CategoryId)     REFERENCES Categories(CategoryId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Suppliers     FOREIGN KEY (SupplierId)     REFERENCES Suppliers(SupplierId),
    CONSTRAINT FK_Products_Units         FOREIGN KEY (UnitId)         REFERENCES Units(UnitId)
);
GO

-- =========================================================
-- Статусы заказов (редактируются из приложения)
-- =========================================================
CREATE TABLE OrderStatuses
(
    StatusId   INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Пункты выдачи (редактируются из приложения)
-- =========================================================
CREATE TABLE PickupPoints
(
    PickupPointId INT IDENTITY(1,1) PRIMARY KEY,
    Address       NVARCHAR(300) NOT NULL UNIQUE
);
GO

-- =========================================================
-- Заказы
-- =========================================================
CREATE TABLE Orders
(
    OrderId        INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode      NVARCHAR(20)  NOT NULL UNIQUE,
    StatusId       INT           NOT NULL,
    PickupPointId  INT           NOT NULL,
    OrderDate      DATE          NOT NULL,
    DeliveryDate   DATE          NULL,
    UserId         INT           NULL,
    CONSTRAINT FK_Orders_Statuses     FOREIGN KEY (StatusId)      REFERENCES OrderStatuses(StatusId),
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users        FOREIGN KEY (UserId)        REFERENCES Users(UserId)
);
GO

-- =========================================================
-- Состав заказа
-- =========================================================
CREATE TABLE OrderItems
(
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT NOT NULL,
    ProductId   INT NOT NULL,
    Quantity    INT NOT NULL CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders   FOREIGN KEY (OrderId)   REFERENCES Orders(OrderId)   ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

-- =========================================================
-- Заполнение справочников (минимум для старта)
-- Все эти значения можно дополнять/менять прямо в приложении
-- =========================================================
INSERT INTO Roles (RoleName) VALUES
(N'Клиент'), (N'Менеджер'), (N'Администратор');

INSERT INTO Users (Login, Password, FullName, RoleId) VALUES
(N'client',  N'client',  N'Иванов Иван Иванович',    1),
(N'manager', N'manager', N'Петров Пётр Петрович',    2),
(N'admin',   N'admin',   N'Сидоров Сидор Сидорович', 3);

-- Стартовые категории — минимальный набор, остальные добавляются через UI
INSERT INTO Categories (CategoryName) VALUES
(N'Общая');

INSERT INTO Manufacturers (ManufacturerName) VALUES
(N'Не указан');

INSERT INTO Suppliers (SupplierName) VALUES
(N'Не указан');

INSERT INTO Units (UnitName) VALUES
(N'шт'), (N'пара'), (N'упак'), (N'кг');

INSERT INTO OrderStatuses (StatusName) VALUES
(N'Новый'), (N'В обработке'), (N'Готов к выдаче'), (N'Завершён'), (N'Отменён');

INSERT INTO PickupPoints (Address) VALUES
(N'Основной пункт выдачи');

-- =========================================================
-- Таблица товаров намеренно оставлена пустой —
-- база универсальна и наполняется через приложение
-- =========================================================

GO

PRINT N'База данных ShopDB успешно создана.';
GO
