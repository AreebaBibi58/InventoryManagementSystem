Create Database GroceryInventoryDB
Use GroceryInventoryDB

-- ====================================
-- 1. Login Screen Tables & Proceedures
-- ====================================

Create table Users(
  Username  varchar(50),
  Password varchar(50)
  );

Go
Create procedure sp_VerifyLogin
  @Username Varchar(50),
  @Password Varchar(50)
AS
Begin
  Select * from Users
  where Username=@Username AND Password=@Password;
End;
Go
INSERT INTO Users (Username, Password) VALUES ('Areeba', '123');
INSERT INTO Users (Username, Password) VALUES ('Zunaina', '456');
INSERT INTO Users (Username, Password) VALUES ('Nadia', '789');







-- ====================================
-- 2. Product Management Screen 
-- ====================================

Create table Products(
ID  int identity(1,1) primary key,
Name varchar(100) not null,
Price decimal(10,2) check (Price>=0),
Quantity Int check (Quantity >=0),
Description Varchar(500),
Quality varchar(50),
Category Varchar(50),
Supplier varchar(100)
);

-- Add product button k liye Procedure
Go
CREATE PROCEDURE sp_AddProduct
    @Name VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT,
    @Description VARCHAR(255),
    @Quality VARCHAR(50),
    @Category VARCHAR(50),
    @Supplier VARCHAR(100)
AS
BEGIN
    INSERT INTO Products (Name, Price, Quantity, Description, Quality, Category, Supplier)
    VALUES (@Name, @Price, @Quantity, @Description, @Quality, @Category, @Supplier);
END;
GO

-- 'Edit Product' Button ke liye Procedure
CREATE PROCEDURE sp_EditProduct
    @ID INT,
    @Name VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT,
    @Description VARCHAR(255),
    @Quality VARCHAR(50),
    @Category VARCHAR(50),
    @Supplier VARCHAR(100)
AS
BEGIN
    UPDATE Products
    SET Name = @Name, Price = @Price, Quantity = @Quantity, 
        Description = @Description, Quality = @Quality, 
        Category = @Category, Supplier = @Supplier
    WHERE ID = @ID;
END;
GO

-- 'Delete Product' Button ke liye Procedure
CREATE PROCEDURE sp_DeleteProduct
    @ID INT
AS
BEGIN
    DELETE FROM Products WHERE ID = @ID;
END;
GO

-- 'View Product List' Button ke liye Procedure
CREATE PROCEDURE sp_ViewProductList
AS
BEGIN
    SELECT * FROM Products;
END;
GO









-- ====================================
-- 3. Supplier Management Screen 
-- ====================================

CREATE TABLE Suppliers (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Contact VARCHAR(20),
    Address VARCHAR(255),
    Email VARCHAR(100) UNIQUE, -- UNIQUE lagaya taake email repeat na ho
    Description VARCHAR(500),
    Category VARCHAR(50)
);

-- 'Add Supplier' Button ke liye Procedure
Go
CREATE PROCEDURE sp_AddSupplier
    @Name VARCHAR(100),
    @Contact VARCHAR(20),
    @Address VARCHAR(255),
    @Email VARCHAR(100),
    @Description VARCHAR(500),
    @Category VARCHAR(50)
AS
BEGIN
    INSERT INTO Suppliers (Name, Contact, Address, Email, Description, Category)
    VALUES (@Name, @Contact, @Address, @Email, @Description, @Category);
END;

-- 'Edit Supplier' Button ke liye Procedure
Go
CREATE PROCEDURE sp_EditSupplier
    @ID INT,
    @Name VARCHAR(100),
    @Contact VARCHAR(20),
    @Address VARCHAR(255),
    @Email VARCHAR(100),
    @Description VARCHAR(500),
    @Category VARCHAR(50)
AS
BEGIN
    UPDATE Suppliers
    SET Name = @Name, Contact = @Contact, Address = @Address, 
        Email = @Email, Description = @Description, Category = @Category
    WHERE ID = @ID;
END;

-- 'Delete Supplier' Button ke liye Procedure
Go
CREATE PROCEDURE sp_DeleteSupplier
    @ID INT
AS
BEGIN
    DELETE FROM Suppliers WHERE ID = @ID;
END;

-- 'View Supplier List' Button ke liye Procedure
Go
CREATE PROCEDURE sp_ViewSupplierList
AS
BEGIN
    SELECT * FROM Suppliers;
END;









-- ====================================
-- 4. Stock Management Screen 
-- ====================================

-- 1. TABLES: IN aur OUT ke liye 2 alag tables bana letay hain
CREATE TABLE Stock_In (
    Product_ID INT,
    Quantity INT
);
Select * from Stock_In
Select * from Stock_Out
CREATE TABLE Stock_Out (
    Product_ID INT,
    Quantity INT
);

-- ====================================
-- IN WALA KAAM (Button, Procedure, Trigger)
-- ====================================

-- Button 'Record Stock IN' dabane par ye chalega
CREATE PROCEDURE sp_RecordStockIN
    @Product_ID INT,
    @Quantity INT
AS
BEGIN
    INSERT INTO Stock_In (Product_ID, Quantity) VALUES (@Product_ID, @Quantity);
END;

-- TRIGGER (Sirf Plus karne ke liye):
CREATE TRIGGER trg_StockIn
ON Stock_In
AFTER INSERT
AS
BEGIN
    DECLARE @ProdID INT, @Qty INT;
    SELECT @ProdID = Product_ID, @Qty = Quantity FROM INSERTED;
    
    -- Main Products table mein quantity PLUS (+) kar dega
    UPDATE Products SET Quantity = Quantity + @Qty WHERE ID = @ProdID;
END;

-- ====================================
-- OUT WALA KAAM (Button, Procedure, Trigger)
-- ====================================

-- Button 'Record Stock Out' dabane par ye chalega
CREATE PROCEDURE sp_RecordStockOut
    @Product_ID INT,
    @Quantity INT
AS
BEGIN
    INSERT INTO Stock_Out (Product_ID, Quantity) VALUES (@Product_ID, @Quantity);
END;

-- TRIGGER (Sirf Minus karne ke liye):
CREATE TRIGGER trg_StockOut
ON Stock_Out
AFTER INSERT
AS
BEGIN
    DECLARE @ProdID INT, @Qty INT;
    SELECT @ProdID = Product_ID, @Qty = Quantity FROM INSERTED;
    
    -- Main Products table mein se quantity MINUS (-) kar dega
    UPDATE Products SET Quantity = Quantity - @Qty WHERE ID = @ProdID;
END;

-- ====================================
-- STATUS WALA KAAM (View Stock Status Button)
-- ====================================

-- Ye procedure tumhara "Status" dikhayega
CREATE PROCEDURE sp_ViewStockStatus
AS
BEGIN
    SELECT 
        ID AS Product_ID, 
        Name AS Product_Name, 
        Quantity,
        -- Yahan humne "Status" ka naya column bana diya jo khud batayega!
        CASE 
            WHEN Quantity = 0 THEN 'Out of Stock'
            WHEN Quantity < 10 THEN 'Low Stock'
            ELSE 'Available'
        END AS Status
    FROM Products;
END;















-- ====================================
-- 5. Order Management Screen
-- ====================================

-- 1. Table: Orders ka record rakhne ke liye
CREATE TABLE Orders (
    Order_ID INT IDENTITY(1,1) PRIMARY KEY, -- Auto generate hogi
    Product_ID INT NOT NULL,                -- User screen par likhega
    Supplier_Name VARCHAR(100),             -- User screen par likhega
    Quantity INT NOT NULL,                  -- User screen par likhega
    Order_Date DATETIME DEFAULT GETDATE()   -- Aaj ki date khud uthayega
);

-- 2. 'Place Order' Button ke liye Procedure
CREATE PROCEDURE sp_PlaceOrder
    @Product_ID INT,
    @Supplier_Name VARCHAR(100),
    @Quantity INT
AS
BEGIN
    INSERT INTO Orders (Product_ID, Supplier_Name, Quantity)
    VALUES (@Product_ID, @Supplier_Name, @Quantity);
END;

-- 3. 'View Orders' Button ke liye Procedure
CREATE PROCEDURE sp_ViewOrders
AS
BEGIN
    SELECT * FROM Orders;
END;

-- 4. 'Cancel Order' (Delete) Button ke liye Procedure
CREATE PROCEDURE sp_CancelOrder
    @Order_ID INT
AS
BEGIN
    DELETE FROM Orders WHERE Order_ID = @Order_ID;
END;
























-- ====================================
-- 6. Reports Screen 
-- ====================================

-- 1. YEH HAI HAMARA FUNCTION (Calculator)
CREATE FUNCTION fn_CalculateStockValue (@ProductID INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @TotalValue DECIMAL(10,2);
    
    -- Formula: Price ko Quantity se multiply karna
    SELECT @TotalValue = (Price * Quantity)
    FROM Products
    WHERE ID = @ProductID;
    
    RETURN ISNULL(@TotalValue, 0); -- Agar kuch na mile to 0 bhej de
END;

-- 2. 'Generate Report' Button ke liye Procedure
CREATE PROCEDURE sp_GenerateInventoryReport
AS
BEGIN
    -- Ye procedure sab products ki list aur unki total value dikhayega
    SELECT 
        ID AS Product_ID,
        Name AS Product_Name,
        Price,
        Quantity,
        -- Yahan humne apna Function call kiya hai:
        dbo.fn_CalculateStockValue(ID) AS Total_Amount_Rupees
    FROM Products;
END;