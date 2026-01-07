USE master

CREATE DATABASE MyMarket

USE MyMarket

CREATE TABLE [User] (
  [ID] int PRIMARY KEY identity(1,1),
  [FullName] nvarchar(255),
  [Email] nvarchar(255) UNIQUE,
  [Password] nvarchar(255),

);


CREATE TABLE [ProductCategory] (
  [ID] int PRIMARY KEY identity(1,1),
  [Name] nvarchar(255),
  [Description] nvarchar(255)
);


CREATE TABLE [Product] (
  [ID] int PRIMARY KEY identity(1,1),
  [Name] nvarchar(255),
  [Description] nvarchar(255),
  [Price] decimal,
  [StockQuantity] int,
  [CategoryID] int FOREIGN KEY REFERENCES ProductCategory (ID)

)


CREATE TABLE [Order] (
  [ID] int PRIMARY KEY identity(1,1),
  [Amount] decimal,
  [PaidAt] datetime,
  [UserID] int FOREIGN KEY REFERENCES [User] (ID)
)


CREATE TABLE [OrderItem] (
  [ID] int PRIMARY KEY identity(1,1),
  [ProductID] int FOREIGN KEY REFERENCES Product (ID),
  [OrderID] int FOREIGN KEY REFERENCES [Order] (ID),
  [Quantity] int,
  [UnitPrice] decimal
)



CREATE TABLE PaymentMathod (
    ID int PRIMARY KEY IDENTITY(1,1),
    MethodName varchar(50)
);

CREATE TABLE PaymentTransaction (
    ID int IDENTITY(1,1) PRIMARY KEY,
    OrderID int FOREIGN KEY REFERENCES [Order](ID),
    
    PaymentMathodID int FOREIGN KEY REFERENCES PaymentMathod (ID),
	
);
CREATE TABLE [Receipt] (
  [ID] int PRIMARY KEY identity(1,1),
  [IssuedAt] datetime,
  [Notes] nvarchar(255),
  [ReceiptFilePath] nvarchar(255),
   [PaymentTransactionID] int FOREIGN KEY REFERENCES PaymentTransaction (ID)

)



-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· User
INSERT INTO [User] (FullName, Email, Password) VALUES
('John Smith', 'john.smith@email.com', 'hashed_password_1'),
('Emma Johnson', 'emma.j@email.com', 'hashed_password_2'),
('Michael Brown', 'm.brown@email.com', 'hashed_password_3'),
('Sarah Davis', 'sarah.davis@email.com', 'hashed_password_4'),
('Robert Wilson', 'robert.w@email.com', 'hashed_password_5');

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· ProductCategory
INSERT INTO ProductCategory (Name, Description) VALUES
('Electronics', 'Devices, gadgets, and electronic appliances'),
('Clothing', 'Apparel, shoes, and accessories'),
('Books', 'Fiction, non-fiction, and educational books'),
('Home & Kitchen', 'Home appliances and kitchen utensils'),
('Sports', 'Sports equipment and outdoor gear');

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· Product
INSERT INTO Product (Name, Description, Price, StockQuantity, CategoryID) VALUES
('Smartphone X10', 'Latest smartphone with 128GB storage', 699.99, 50, 1),
('Wireless Headphones', 'Noise-cancelling Bluetooth headphones', 149.99, 100, 1),
('Cotton T-Shirt', '100% cotton plain t-shirt', 19.99, 200, 2),
('Jeans', 'Blue denim jeans regular fit', 49.99, 150, 2),
('Programming Book', 'Learn programming in 30 days', 29.99, 75, 3),
('Cookbook', 'Healthy recipes for everyday cooking', 24.99, 60, 3),
('Coffee Maker', 'Automatic drip coffee machine', 79.99, 40, 4),
('Blender', 'High-speed blender for smoothies', 59.99, 30, 4),
('Yoga Mat', 'Non-slip exercise mat', 34.99, 80, 5),
('Football', 'Official size football', 29.99, 120, 5);

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· Order
INSERT INTO [Order] (Amount, PaidAt, UserID) VALUES
(869.97, '2024-01-15 10:30:00', 1),
(129.98, '2024-01-16 14:45:00', 2),
(59.98, '2024-01-17 09:15:00', 3),
(154.98, '2024-01-18 16:20:00', 1),
(29.99, '2024-01-19 11:10:00', 4);

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· OrderItem
INSERT INTO OrderItem (ProductID, OrderID, Quantity, UnitPrice) VALUES
(1, 1, 1, 699.99),  -- Smartphone
(3, 1, 2, 19.99),   -- 2 T-Shirts
(5, 2, 1, 29.99),   -- Programming Book
(6, 2, 1, 24.99),   -- Cookbook
(9, 2, 2, 34.99),   -- 2 Yoga Mats
(7, 3, 1, 79.99),   -- Coffee Maker
(8, 3, 1, 59.99),   -- Blender
(4, 4, 3, 49.99),   -- 3 Jeans
(10, 5, 1, 29.99);  -- Football

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· PaymentMathod
INSERT INTO PaymentMathod (MethodName) VALUES
('Credit Card'),
('PayPal'),
('Cash on Delivery'),
('Bank Transfer'),
('Apple Pay');

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· PaymentTransaction
INSERT INTO PaymentTransaction (OrderID, PaymentMathodID) VALUES
(1, 1),  -- Order 1 paid with Credit Card
(2, 2),  -- Order 2 paid with PayPal
(3, 1),  -- Order 3 paid with Credit Card
(4, 3),  -- Order 4 paid with Cash on Delivery
(5, 4);  -- Order 5 paid with Bank Transfer

-- ≈œŒ«· «·»Ì«‰«  ›Ì ÃœÊ· Receipt
INSERT INTO [Receipt] (IssuedAt, Notes, ReceiptFilePath, PaymentTransactionID) VALUES
('2024-01-15 10:35:00', 'Electronic receipt - Order #1001', '/receipts/order_1001.pdf', 1),
('2024-01-16 14:50:00', 'Purchase confirmation - Books & Sports', '/receipts/order_1002.pdf', 2),
('2024-01-17 09:20:00', 'Home appliances receipt', '/receipts/order_1003.pdf', 3),
('2024-01-18 16:25:00', 'Clothing purchase - 3 items', '/receipts/order_1004.pdf', 4),
('2024-01-19 11:15:00', 'Sports equipment - Football', '/receipts/order_1005.pdf', 5);
