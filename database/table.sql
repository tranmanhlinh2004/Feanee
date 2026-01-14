create database feane
go
use feane

create table Role(											/*bảng  chức vụ: Nhân viên, Admin,....*/
	Role_id int identity(1,1) primary key not null,
	RoleName nvarchar(30)
)
CREATE TABLE Vouchers (
    VoucherId INT IDENTITY(1,1) PRIMARY KEY,

    Code NVARCHAR(50) NOT NULL UNIQUE,       -- Mã giảm giá: SALE10, TET2026...

    DiscountType NVARCHAR(20) NOT NULL,       -- 'Percent' | 'Amount'

    DiscountValue DECIMAL(18,2) NOT NULL,     -- % hoặc số tiền giảm

    MaxDiscount DECIMAL(18,2) NULL,           -- Giảm tối đa (dùng cho %)

    MinOrderAmount DECIMAL(18,2) DEFAULT 0,   -- Đơn tối thiểu

    Quantity INT NOT NULL,                    -- Tổng số lượt dùng

    UsedCount INT DEFAULT 0,                  -- Đã dùng bao nhiêu lần

    StartDate DATETIME NOT NULL,              -- Ngày bắt đầu

    EndDate DATETIME NOT NULL,                -- Ngày kết thúc

    IsActive BIT DEFAULT 1,                   -- Bật / tắt voucher

    CreatedAt DATETIME DEFAULT GETDATE()
);

create table Account(
	Account_id int identity(1,1) primary key not null,
	Avatar nvarchar(max),
	UserName varchar(100),
	Password char(100),
	Fullname nvarchar(255),
	Email nvarchar(255),
	Phone char(10),
	Role_id int foreign key references Role(Role_id),
	IsActive bit not null
)
create table User(
	User_id int identity(1,1) primary key not null,
	Fullname nvarchar(255),
	Age int,
	Male nvarchar(5),
	Phone char(10),
	Email char(100),
	Address nvarchar(50)
)
create table Staff(
	Staff_id int identity(1,1) primary key not null,
	UserName varchar(100),
	Password char(100),
	Fullname nvarchar(250),
	Email varchar(100),
	Phone char(10),
	Role_id int foreign key references Role(Role_id),
	IsActive bit
)
create table ParentMenu(
	ParentMenu_id int identity(1,1) primary key not null,
	Title nvarchar(50),
	Alias varchar(255),
	Levels int,
	Position int,
	IsActive bit not null
)

/*
create table SubMenu(
	SubMenu_id int identity(1,1) primary key not null,
	Title nvarchar(50),
	Alias varchar(255),
	Levels int,
	Position int,
	IsActive bit not null,
	ParentMenu_id int foreign key references ParentMenu(ParentMenu_id)
)
*/

create table Category(
	Category_id int identity(1,1) primary key not null,
	Title nvarchar(50),
	Alias nvarchar(255),
	Description nvarchar(255),
	Position int,
	SeoTitle nvarchar(255),
	SeoDescription nvarchar(255),
	SeoKeywords nvarchar(255),
	IsActive bit  not null,
	CreatedDate datetime,
	CreatedBy nvarchar(255),
	ModifiedDate datetime,
	ModifiedBy nvarchar(255),
)
select * from Category
select * from Blog
create table ProductCategory(
	Category_id int identity(1,1) primary key not null,	
	Title nvarchar(50),
	Alias nvarchar(255),
	Description nvarchar(255),
	Icon nvarchar(255),
	Position int,
	CreatedDate datetime,
	CreatedBy nvarchar(255),
	ModifiedDate datetime,
	ModifiedBy nvarchar(255),
	IsActive bit not null
)

create table Product(
	Product_id int identity(1,1) primary key not null,
	Category_id int foreign key references ProductCategory(Category_id),
	ProductName nvarchar(255),
	Alias nvarchar(255),
	Description nvarchar(255),
	Image nvarchar(255),
	Price decimal(10,2),
	Detail nvarchar(255),
	CreatedDate datetime,
	CreatedBy nvarchar(255),
	ModifiedDate datetime,
	ModifiedBy nvarchar(255),
	IsActive bit,
	Star int
)

create table ProductReview(
	ProductReview_id int identity(1,1) primary key not null,
	Name nvarchar(255), 
	Phone char(10),
	Email nvarchar(255),
	CreatedDate datetime,
	Detail nvarchar(255),
	Product_id int foreign key references Product(Product_id),
	IsActive bit not null
)

create table Blog(
	Blog_id int identity(1,1) primary key not null,
	Title nvarchar(255),
	Alias nvarchar(255),
	Category_id int foreign key references Category(Category_id),
	Descipption nvarchar(255),
	Detail nvarchar(255),		
	Image nvarchar(255),
	SeoTitle nvarchar(255),
	SeoDescription nvarchar(255),
	SeoKeywords nvarchar(255),
	CreatedDate Datetime,
	CreatedBy nvarchar(255),
	EditedDate Datetime,
	EditedBy nvarchar(255)
)

CREATE TABLE BlogView (
    BlogView_id INT IDENTITY(1,1) PRIMARY KEY,
    Blog_id INT NOT NULL,
    ViewedDate DATETIME DEFAULT GETDATE(),
    IpAddress NVARCHAR(50),

    CONSTRAINT FK_BlogView_Blog
        FOREIGN KEY (Blog_id) REFERENCES Blog(Blog_id)
);

CREATE TABLE BlogReaction (
    Reaction_id INT IDENTITY(1,1) PRIMARY KEY,
    Blog_id INT NOT NULL,
    ReactionType NVARCHAR(50), -- Like, Love, Wow...
    CreatedDate DATETIME DEFAULT GETDATE(),
    CreatedBy NVARCHAR(255), -- username hoặc userId

    CONSTRAINT FK_BlogReaction_Blog
        FOREIGN KEY (Blog_id) REFERENCES Blog(Blog_id)
);

CREATE TABLE BlogComment (
    Comment_id INT IDENTITY(1,1) PRIMARY KEY,
    Blog_id INT NOT NULL,
    Account_id INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ParentComment_id INT NULL,

    CONSTRAINT FK_BlogComment_Blog
        FOREIGN KEY (Blog_id) REFERENCES Blog(Blog_id),

    CONSTRAINT FK_BlogComment_Account
        FOREIGN KEY (Account_id) REFERENCES Account(Account_id),

    CONSTRAINT FK_BlogComment_Parent
        FOREIGN KEY (ParentComment_id) REFERENCES BlogComment(Comment_id)
);


create table Contact(
	Contact_id int identity(1,1) primary key not null,
	Name nvarchar(255),
	Phone char(10),
	Email nvarchar(255),
	Message nvarchar(500),
	IsRead bit not null,
	CreatedDate datetime,
	CreatedBy nvarchar(255),
	ModifiedDate datetime,
	ModifiedBy nvarchar(255)
)

create table BookTable(
	Book_id int identity(1,1) primary key not null,
	YourName nvarchar(50),
	PhoneNumber char (10),
	Quantity int,
	BookDate date
)

create table PreOrder(
	Order_id int identity(1,1) primary key not null,
	Account_id int foreign key references Account(Account_id) not null,
	Address nvarchar(255),
	OrderStatus	nvarchar(30), 
	TotalPrice decimal(10,2)
)

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode NVARCHAR(50) UNIQUE NOT NULL,

    AccountId INT NOT NULL foreign key references Account(Account_id),
    OrderStatus INT NOT NULL DEFAULT 1, 
    -- 1: Mới, 2: Đã thanh toán, 3: Hoàn thành, 4: Hủy

    SubTotal DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    VoucherCode NVARCHAR(50) NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,

    PaymentMethod NVARCHAR(50) NULL,   -- COD | VNPAY | MOMO
    PaymentStatus INT DEFAULT 0,        -- 0: Chưa trả, 1: Đã trả

    CreatedAt DATETIME DEFAULT GETDATE(),
	IsActive bit
);


CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT foreign key references Product(Product_id),

    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NULL, -- trigger sẽ set
    LineTotal AS (Quantity * UnitPrice) PERSISTED,

    CONSTRAINT FK_OrderDetails_Order
        FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,


    CONSTRAINT UQ_Order_Product UNIQUE (OrderId, ProductId)
);



CREATE TABLE Inventory (
    Product_id INT PRIMARY KEY,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    UpdatedDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Inventory_Product 
        FOREIGN KEY (Product_id) REFERENCES Product(Product_id)
);

CREATE TABLE Carts (
    CartId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,

    SubTotal DECIMAL(18,2) DEFAULT 0,          -- Tổng tiền chưa giảm
    DiscountAmount DECIMAL(18,2) DEFAULT 0,    -- Số tiền giảm
    VoucherCode NVARCHAR(50) NULL,              -- Mã voucher đang áp
    TotalAmount AS (SubTotal - DiscountAmount) PERSISTED,

    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,

    CONSTRAINT FK_Carts_Account
        FOREIGN KEY (AccountId)
        REFERENCES Account(Account_Id)
        ON DELETE CASCADE,
	CONSTRAINT FK_Carts_Voucher
    FOREIGN KEY (VoucherCode)
    REFERENCES Vouchers(Code)
);



CREATE TABLE CartItems (
    CartItemId INT IDENTITY(1,1) PRIMARY KEY,
    CartId INT NOT NULL,
    ProductId INT NOT NULL,

    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL,          -- Giá tại thời điểm thêm
    LineTotal AS (Quantity * UnitPrice) PERSISTED,

    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_CartItems_Carts
        FOREIGN KEY (CartId)
        REFERENCES Carts(CartId)
        ON DELETE CASCADE,

    CONSTRAINT FK_CartItems_Product
        FOREIGN KEY (ProductId)
        REFERENCES Product(Product_Id),

    CONSTRAINT UQ_Cart_Product UNIQUE (CartId, ProductId)
);


create table Payment(
	Payment_id int identity(1,1) primary key not null,
	Account_id int foreign key references Account(Account_id),
	PaymentMethod nvarchar(30),
	PaymentDate Datetime,
)