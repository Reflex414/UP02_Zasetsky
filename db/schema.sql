-- База данных для ООО «СтройМатериалы» (StroyMaterialsDB)
-- Третья нормальная форма (3НФ) с обеспечением ссылочной целостности

USE master;
GO
IF DB_ID(N'StroyMaterialsDB') IS NOT NULL
BEGIN
    ALTER DATABASE [StroyMaterialsDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [StroyMaterialsDB];
END
GO
CREATE DATABASE [StroyMaterialsDB];
GO
USE [StroyMaterialsDB];
GO

CREATE TABLE dbo.Roles
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);

CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleId INT NOT NULL CONSTRAINT FK_Users_Roles FOREIGN KEY REFERENCES dbo.Roles(Id),
    FullName NVARCHAR(200) NOT NULL,
    Login NVARCHAR(150) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password NVARCHAR(150) NOT NULL
);

CREATE TABLE dbo.Categories
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);

CREATE TABLE dbo.Units
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Units_Name UNIQUE
);

CREATE TABLE dbo.Suppliers
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE
);

CREATE TABLE dbo.Manufacturers
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE
);

CREATE TABLE dbo.Products
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Article NVARCHAR(50) NOT NULL CONSTRAINT UQ_Products_Article UNIQUE,
    Name NVARCHAR(255) NOT NULL,
    UnitId INT NOT NULL CONSTRAINT FK_Products_Units FOREIGN KEY REFERENCES dbo.Units(Id),
    Price DECIMAL(18, 2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    SupplierId INT NOT NULL CONSTRAINT FK_Products_Suppliers FOREIGN KEY REFERENCES dbo.Suppliers(Id),
    ManufacturerId INT NOT NULL CONSTRAINT FK_Products_Manufacturers FOREIGN KEY REFERENCES dbo.Manufacturers(Id),
    CategoryId INT NOT NULL CONSTRAINT FK_Products_Categories FOREIGN KEY REFERENCES dbo.Categories(Id),
    Discount DECIMAL(5, 2) NOT NULL CONSTRAINT DF_Products_Discount DEFAULT (0) CONSTRAINT CK_Products_Discount CHECK (Discount >= 0 AND Discount <= 100),
    StockQuantity INT NOT NULL CONSTRAINT DF_Products_StockQuantity DEFAULT (0) CONSTRAINT CK_Products_StockQuantity CHECK (StockQuantity >= 0),
    Description NVARCHAR(MAX) NULL,
    ImagePath NVARCHAR(500) NULL
);

CREATE TABLE dbo.PickupPoints
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY,
    Address NVARCHAR(500) NOT NULL CONSTRAINT UQ_PickupPoints_Address UNIQUE
);

CREATE TABLE dbo.OrderStatuses
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatuses PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_OrderStatuses_Name UNIQUE
);

CREATE TABLE dbo.Orders
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NOT NULL,
    PickupPointId INT NOT NULL CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY REFERENCES dbo.PickupPoints(Id),
    ClientId INT NULL CONSTRAINT FK_Orders_Users FOREIGN KEY REFERENCES dbo.Users(Id),
    PickupCode INT NOT NULL,
    StatusId INT NOT NULL CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY REFERENCES dbo.OrderStatuses(Id)
);

CREATE TABLE dbo.OrderItems
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId INT NOT NULL CONSTRAINT FK_OrderItems_Orders FOREIGN KEY REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
    ProductId INT NOT NULL CONSTRAINT FK_OrderItems_Products FOREIGN KEY REFERENCES dbo.Products(Id) ON DELETE NO ACTION,
    Quantity INT NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT UQ_OrderItems_OrderProduct UNIQUE (OrderId, ProductId)
);
GO

INSERT INTO dbo.Roles (Name) VALUES (N'Администратор');
INSERT INTO dbo.Roles (Name) VALUES (N'Менеджер');
INSERT INTO dbo.Roles (Name) VALUES (N'Авторизированный клиент');

INSERT INTO dbo.Units (Name) VALUES (N'шт.');

INSERT INTO dbo.Suppliers (Name) VALUES (N'М500');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Изостронг');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Knauf');
INSERT INTO dbo.Suppliers (Name) VALUES (N'MixMaster');
INSERT INTO dbo.Suppliers (Name) VALUES (N'ЛСР');
INSERT INTO dbo.Suppliers (Name) VALUES (N'ВОЛМА');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Vinylon');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Павловский завод');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Weber');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Hesler');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Armero');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Wenzo Roma');
INSERT INTO dbo.Suppliers (Name) VALUES (N'KILIMGRIN');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Исток');
INSERT INTO dbo.Suppliers (Name) VALUES (N'RUIZ');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Husqvarna');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Delta');

INSERT INTO dbo.Manufacturers (Name) VALUES (N'М500');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Изостронг');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Knauf');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'MixMaster');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'ЛСР');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'ВОЛМА');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Vinylon');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Павловский завод');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Weber');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Hesler');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Armero');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Wenzo Roma');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'KILIMGRIN');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Исток');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'RUIZ');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Husqvarna');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Delta');

INSERT INTO dbo.Categories (Name) VALUES (N'Общестроительные материалы');
INSERT INTO dbo.Categories (Name) VALUES (N'Стеновые и фасадные материалы');
INSERT INTO dbo.Categories (Name) VALUES (N'Сухие строительные смеси и гидроизоляция');
INSERT INTO dbo.Categories (Name) VALUES (N'Ручной инструмент');
INSERT INTO dbo.Categories (Name) VALUES (N'Защита лица, глаз, головы');

INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Завершен');
INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Новый');

INSERT INTO dbo.PickupPoints (Address) VALUES (N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'614164, г.Лесной, ул. Степная, 30');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO dbo.PickupPoints (Address) VALUES (N'190949, г. Лесной, ул. Мичурина, 26');

INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'PMEZMH', N'Цемент', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 440.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'М500'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'М500'), (SELECT Id FROM dbo.Categories WHERE Name = N'Общестроительные материалы'), 8.00, 34, N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', N'images/PMEZMH.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'BPV4MM', N'Пленка техническая', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 8.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Изостронг'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Изостронг'), (SELECT Id FROM dbo.Categories WHERE Name = N'Общестроительные материалы'), 8.00, 2, N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', N'images/BPV4MM.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'JVL42J', N'Пленка техническая', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 13.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Изостронг'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Изостронг'), (SELECT Id FROM dbo.Categories WHERE Name = N'Общестроительные материалы'), 4.00, 34, N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', N'images/JVL42J.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'F895RB', N'Песок строительный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 102.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Categories WHERE Name = N'Общестроительные материалы'), 6.00, 7, N'Песок строительный 50 кг', N'images/F895RB.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'3XBOTN', N'Керамзит фракция', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 110.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'MixMaster'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'MixMaster'), (SELECT Id FROM dbo.Categories WHERE Name = N'Общестроительные материалы'), 5.00, 21, N'Керамзит фракция 10-20 мм 0,05 куб.м', N'images/3XBOTN.jpeg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'3L7RCZ', N'Газобетон', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 7400.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ЛСР'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ЛСР'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 2.00, 20, N'Газобетон ЛСР 100х250х625 мм D400', N'images/3L7RCZ.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'S72AM3', N'Пазогребневая плита', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 500.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 5.00, 35, N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', N'images/S72AM3.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'2G3280', N'Угол наружный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 795.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Vinylon'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Vinylon'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 9.00, 20, N'Угол наружный Vinylon 3050 мм серо-голубой', N'images/2G3280.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'MIO8YV', N'Кирпич', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 30.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 9.00, 31, N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', N'images/MIO8YV.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'UER2QD', N'Скоба для пазогребневой плиты', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 25.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 8.00, 27, N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', N'images/UER2QD.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'ZR70B4', N'Кирпич', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 16.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Павловский завод'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Павловский завод'), (SELECT Id FROM dbo.Categories WHERE Name = N'Стеновые и фасадные материалы'), 3.00, 0, N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'LPDDM4', N'Штукатурка гипсовая', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 500.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 6.00, 38, N'Штукатурка гипсовая Knauf Ротбанд 30 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'LQ48MW', N'Штукатурка гипсовая', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 462.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Weber'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Weber'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 6.00, 33, N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'O43COU', N'Шпаклевка', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 750.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ВОЛМА'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 1.00, 16, N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'M26EXW', N'Клей для плитки, керамогранита и камня', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 340.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 8.00, 0, N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'K0YACK', N'Смесь цементно-песчаная', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 160.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'MixMaster'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'MixMaster'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 8.00, 19, N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'ASPXSG', N'Ровнитель', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 711.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Weber'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Weber'), (SELECT Id FROM dbo.Categories WHERE Name = N'Сухие строительные смеси и гидроизоляция'), 10.00, 20, N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'ZKQ5FF', N'Лезвие для ножа', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 65.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 6.00, 6, N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'4WZEOT', N'Лезвие для ножа', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 110.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Armero'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Armero'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 6.00, 17, N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'4JR1HN', N'Шпатель', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 26.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 6.00, 7, N'Шпатель малярный 100 мм с пластиковой ручкой', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'Z3XFSP', N'Нож строительный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 63.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Hesler'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 8.00, 5, N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'I6MH89', N'Валик', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 326.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Wenzo Roma'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Wenzo Roma'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 12.00, 3, N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'83M5ME', N'Кисть', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 122.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Armero'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Armero'), (SELECT Id FROM dbo.Categories WHERE Name = N'Ручной инструмент'), 9.00, 26, N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'61PGH3', N'Очки защитные', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 184.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'KILIMGRIN'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'KILIMGRIN'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 6.00, 25, N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'GN6ICZ', N'Каска защитная', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 154.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Исток'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Исток'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 15.00, 8, N'Каска защитная Исток (КАС001О) оранжевая', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'Z3LO0U', N'Очки защитные', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 228.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'RUIZ'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'RUIZ'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 9.00, 11, N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'QHNOKR', N'Маска защитная', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 251.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Исток'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Исток'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 2.00, 22, N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'EQ6RKO', N'Подшлемник', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 36.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Husqvarna'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Husqvarna'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 17.00, 22, N'Подшлемник для каски одноразовый', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'81F1WG', N'Каска защитная', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 1500.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Delta'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Delta'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 2.00, 13, N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', NULL);
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'0YGHZ7', N'Очки защитные', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 700.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Husqvarna'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Husqvarna'), (SELECT Id FROM dbo.Categories WHERE Name = N'Защита лица, глаз, головы'), 9.00, 36, N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', NULL);

INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-27', '2025-04-20', 1, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Михайлюк Анна Вячеславовна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Михайлюк Анна Вячеславовна')), 901, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'PMEZMH'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'BPV4MM'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2024-09-28', '2025-04-21', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Ситдикова Елена Анатольевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Ситдикова Елена Анатольевна')), 902, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'JVL42J'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'F895RB'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-21', '2025-04-22', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Никифорова Весения Николаевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Никифорова Весения Николаевна')), 903, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'3XBOTN'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'3L7RCZ'), 10);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-20', '2025-04-23', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 904, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'S72AM3'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'2G3280'), 4);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-17', '2025-04-24', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Михайлюк Анна Вячеславовна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Михайлюк Анна Вячеславовна')), 905, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'MIO8YV'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'UER2QD'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-01', '2025-04-25', 15, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Ситдикова Елена Анатольевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Ситдикова Елена Анатольевна')), 906, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'ZR70B4'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'LPDDM4'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-28', '2025-04-26', 3, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Никифорова Весения Николаевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Никифорова Весения Николаевна')), 907, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'LQ48MW'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'O43COU'), 10);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-31', '2025-04-27', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 908, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'M26EXW'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'K0YACK'), 4);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-04-02', '2025-04-28', 5, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Никифорова Весения Николаевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Никифорова Весения Николаевна')), 909, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'ASPXSG'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'ZKQ5FF'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-04-03', '2025-04-29', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 910, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'4WZEOT'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'4JR1HN'), 5);
GO