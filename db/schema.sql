-- База данных для ООО «МирИгрушек» (MirIgrushekDB)
-- Третья нормальная форма (3НФ) с обеспечением ссылочной целостности

USE master;
GO
IF DB_ID(N'MirIgrushekDB') IS NOT NULL
BEGIN
    ALTER DATABASE [MirIgrushekDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [MirIgrushekDB];
END
GO
CREATE DATABASE [MirIgrushekDB];
GO
USE [MirIgrushekDB];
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

INSERT INTO dbo.Suppliers (Name) VALUES (N'Pikeshop');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Playbig');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Knauf');
INSERT INTO dbo.Suppliers (Name) VALUES (N'CHILITOY');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Vinylon');

INSERT INTO dbo.Manufacturers (Name) VALUES (N'ABSпластик');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'BambiniFelici');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Junion');

INSERT INTO dbo.Categories (Name) VALUES (N'Игровой набор');
INSERT INTO dbo.Categories (Name) VALUES (N'Конструктор');
INSERT INTO dbo.Categories (Name) VALUES (N'Детский музыкальный инструмент');
INSERT INTO dbo.Categories (Name) VALUES (N'Машинка');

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
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Михайлюк Анна Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Ситдикова Елена Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Менеджер'), N'Никифорова Весения Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Степанов Михаил Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Ворсин Петр Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Старикова Елена Павловна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT Id FROM dbo.Roles WHERE Name = N'Авторизированный клиент'), N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'PMEZMH', N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 1414.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Pikeshop'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ABSпластик'), (SELECT Id FROM dbo.Categories WHERE Name = N'Игровой набор'), 22.00, 50, N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', N'images/1.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'BPV4MM', N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 771.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Playbig'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ABSпластик'), (SELECT Id FROM dbo.Categories WHERE Name = N'Конструктор'), 15.00, 26, N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', N'images/2.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'JVL42J', N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 2750.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Playbig'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'BambiniFelici'), (SELECT Id FROM dbo.Categories WHERE Name = N'Детский музыкальный инструмент'), 15.00, 0, N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', N'images/3.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'F895RB', N'Машинка игрушка диско шар светящаяся музыкальная', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 368.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'ABSпластик'), (SELECT Id FROM dbo.Categories WHERE Name = N'Машинка'), 6.00, 7, N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', N'images/4.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'3XBOTN', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 3426.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'BambiniFelici'), (SELECT Id FROM dbo.Categories WHERE Name = N'Игровой набор'), 10.00, 21, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', N'images/5.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'3L7RCZ', N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 7400.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Knauf'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Junion'), (SELECT Id FROM dbo.Categories WHERE Name = N'Игровой набор'), 15.00, 0, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'images/6.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'S72AM3', N'Синтезатор детский с микрофоном 61 клавиша', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 1749.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'CHILITOY'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Junion'), (SELECT Id FROM dbo.Categories WHERE Name = N'Детский музыкальный инструмент'), 10.00, 35, N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', N'images/7.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'2G3280', N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 1624.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Vinylon'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'Junion'), (SELECT Id FROM dbo.Categories WHERE Name = N'Игровой набор'), 9.00, 20, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'images/8.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'MIO8YV', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 305.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Vinylon'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'BambiniFelici'), (SELECT Id FROM dbo.Categories WHERE Name = N'Детский музыкальный инструмент'), 9.00, 31, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'images/9.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath) VALUES (N'UER2QD', N'Большой набор опытов и экспериментов для детей 14 в 1', (SELECT Id FROM dbo.Units WHERE Name = N'шт.'), 2506.00, (SELECT Id FROM dbo.Suppliers WHERE Name = N'Vinylon'), (SELECT Id FROM dbo.Manufacturers WHERE Name = N'BambiniFelici'), (SELECT Id FROM dbo.Categories WHERE Name = N'Игровой набор'), 8.00, 27, N'Большой набор опытов и экспериментов для детей 14 в 1', N'images/10.jpg');

INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-27', '2025-04-20', 1, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 901, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'PMEZMH'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT Id FROM dbo.Products WHERE Article = N'BPV4MM'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2024-09-28', '2025-04-21', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Ворсин Петр Евгеньевич' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Ворсин Петр Евгеньевич')), 902, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'JVL42J'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT Id FROM dbo.Products WHERE Article = N'F895RB'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-21', '2025-04-22', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Старикова Елена Павловна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Старикова Елена Павловна')), 903, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'3XBOTN'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT Id FROM dbo.Products WHERE Article = N'3L7RCZ'), 10);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-20', '2025-04-23', 11, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 904, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'S72AM3'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT Id FROM dbo.Products WHERE Article = N'2G3280'), 4);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-17', '2025-04-24', 2, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Степанов Михаил Артёмович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Степанов Михаил Артёмович')), 905, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'MIO8YV'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT Id FROM dbo.Products WHERE Article = N'UER2QD'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-01', '2025-04-25', 15, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Ворсин Петр Евгеньевич' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Ворсин Петр Евгеньевич')), 906, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'PMEZMH'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT Id FROM dbo.Products WHERE Article = N'BPV4MM'), 2);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-02-28', '2025-04-26', 3, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Старикова Елена Павловна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Старикова Елена Павловна')), 907, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Завершен'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'JVL42J'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT Id FROM dbo.Products WHERE Article = N'F895RB'), 1);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-03-31', '2025-04-27', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 908, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'3XBOTN'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT Id FROM dbo.Products WHERE Article = N'3L7RCZ'), 10);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-04-02', '2025-04-28', 5, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Старикова Елена Павловна' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Старикова Елена Павловна')), 909, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'S72AM3'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT Id FROM dbo.Products WHERE Article = N'2G3280'), 4);
INSERT INTO dbo.Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId) VALUES ('2025-04-03', '2025-04-29', 19, COALESCE((SELECT TOP 1 u.Id FROM dbo.Users u JOIN dbo.Roles rl ON u.RoleId = rl.Id WHERE u.FullName = N'Сазонов Руслан Германович' AND rl.Name = N'Авторизированный клиент'), (SELECT TOP 1 Id FROM dbo.Users WHERE FullName = N'Сазонов Руслан Германович')), 910, (SELECT Id FROM dbo.OrderStatuses WHERE Name = N'Новый'));
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'MIO8YV'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT Id FROM dbo.Products WHERE Article = N'UER2QD'), 2);
GO