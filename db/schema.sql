-- База данных для ООО «ВелосипедДрайв» (VelosipedDriveDB)
-- Третья нормальная форма (3НФ) с обеспечением ссылочной целостности

USE master;
GO
IF DB_ID(N'VelosipedDriveDB') IS NOT NULL
BEGIN
    ALTER DATABASE [VelosipedDriveDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [VelosipedDriveDB];
END
GO
CREATE DATABASE [VelosipedDriveDB];
GO
USE [VelosipedDriveDB];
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

INSERT INTO dbo.Suppliers (Name) VALUES (N'ВелоСтрана');
INSERT INTO dbo.Suppliers (Name) VALUES (N'ЯндексМаркет');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Скилс');
INSERT INTO dbo.Suppliers (Name) VALUES (N'ПерспективаГрупп');
INSERT INTO dbo.Suppliers (Name) VALUES (N'kari');

INSERT INTO dbo.Manufacturers (Name) VALUES (N'Slash');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Shimano');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Skill bike');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'NEXT');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Aero');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Fizard');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'kari');

INSERT INTO dbo.Categories (Name) VALUES (N'Велосипед взрослый горный');
INSERT INTO dbo.Categories (Name) VALUES (N'Велосипед городской подростковый');
INSERT INTO dbo.Categories (Name) VALUES (N'Велосипед городской взрослый');
INSERT INTO dbo.Categories (Name) VALUES (N'Велосипед детский горный');
INSERT INTO dbo.Categories (Name) VALUES (N'Велосипед детский городской');

INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Новый');
INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Завершен');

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

INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Администратор'), N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');

INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 19775.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ВелоСтрана'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Slash'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед взрослый горный'), 30.00, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'images/1.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 19791.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ВелоСтрана'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Slash'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед взрослый горный'), 30.00, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'images/2.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'D325D4', N'Велосипед городской подростковый серый', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 9919.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ЯндексМаркет'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Shimano'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед городской подростковый'), 5.00, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни! Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'images/3.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 16442.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Скилс'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Skill bike'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед городской взрослый'), 15.00, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'images/4.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 17985.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Скилс'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Skill bike'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед взрослый горный'), 18.00, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'images/5.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 17621.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Скилс'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Skill bike'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед взрослый горный'), 20.00, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'images/6.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 13509.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'NEXT'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед взрослый горный'), 4.00, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'images/7.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 15212.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Aero'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед детский горный'), 5.00, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'images/8.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 15126.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'ПерспективаГрупп'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Fizard'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед детский горный'), 25.00, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'images/9.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 6417.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'kari'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'kari'), (SELECT Id FROM dbo.Categories WHERE Name = N'Велосипед детский городской'), 8.00, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', NULL);

INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-02-27', '2023-04-20', 1, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 901, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'А112Т4'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'G843H5'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2022-09-28', '2023-04-21', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Никифорова Весения Николаевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Никифорова Весения Николаевна')), 902, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'G843H5'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'А112Т4'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-03-21', '2023-04-22', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 903, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'D325D4'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'S432T5'), 10);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-02-20', '2023-04-23', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Одинцов Серафим Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Одинцов Серафим Артёмович')), 904, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'F325D4'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'D325D4'), 4);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-03-17', '2023-04-24', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 905, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'G432G6'), 20);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'H542F5'), 20);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-03-01', '2023-04-25', 15, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Никифорова Весения Николаевна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Никифорова Весения Николаевна')), 906, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'А112Т4'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'G843H5'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-02-28', '2023-04-26', 3, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 907, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'C346F5'), 3);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'F256G6'), 3);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-03-31', '2023-04-27', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Одинцов Серафим Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Одинцов Серафим Артёмович')), 908, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'F325D4'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'G432G6'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-04-02', '2023-04-28', 5, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 909, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'J532V5'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'F256G6'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2023-04-03', '2023-04-29', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 910, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'F256G6'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'J532V5'), 5);
GO