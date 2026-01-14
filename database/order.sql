select * from Orders
select * from OrderDetails

INSERT INTO Orders (
    OrderCode,
    AccountId,
    OrderStatus,
    SubTotal,
    DiscountAmount,
    VoucherCode,
    TotalAmount,
    PaymentMethod,
    PaymentStatus,
	IsActive
)
VALUES
('ORD001', 1, 1, 0, 0, NULL, 0, 'COD', 0,1),
('ORD002', 1, 2, 0, 50000, 'SALE10', 0, 'VNPAY', 1,1),
('ORD003', 1, 3, 0, 0, NULL, 0, 'MOMO', 1,1),
('ORD004', 1, 1, 0, 0, NULL, 0, 'COD', 0,1),
('ORD005', 1, 2, 0, 30000, 'SALE5', 0, 'VNPAY', 1,1),
('ORD006', 1, 3, 0, 100000, 'SALE10', 0, 'MOMO', 1,1);




INSERT INTO OrderDetails (OrderId, ProductId, Quantity)
VALUES

(1, 1, 2),   -- Heo quay
(1, 2, 1),   -- Bia Heineken
(1, 3, 4),   -- Sữa chua trái cây


(2, 4, 3),   -- Khoai lang kén
(2, 6, 2),   -- Nước ép táo
(2, 7, 1),   -- Trà sen vàng

(3, 8, 2),   -- Rượu vang đỏ
(3, 9, 1),   -- Nui xào bò
(3, 10, 2),  -- Cơm tấm sườn


(4, 11, 1),  -- Cơm chiên dương châu
(4, 12, 3),  -- Panna cotta
(4, 13, 2),  -- Sandwich trứng


(5, 14, 1),  -- Trà sữa matcha
(5, 22, 2),  -- Súp kem nấm
(5, 16, 4),  -- Rau củ hấp


(6, 17, 1),  -- Phô mai que
(6, 18, 3),  -- Bánh xếp Nhật
(6, 19, 2);  -- Tempura tôm



CREATE TRIGGER TR_OrderDetails_SetUnitPrice
ON OrderDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE od
    SET od.UnitPrice = p.Price
    FROM OrderDetails od
    JOIN inserted i ON od.OrderDetailId = i.OrderDetailId
    JOIN Product p ON p.Product_Id = i.ProductId
    WHERE od.UnitPrice IS NULL; -- CHỐT 1 LẦN
END;



CREATE TRIGGER TR_Orders_UpdateTotal
ON OrderDetails
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE o
    SET 
        o.SubTotal = ISNULL((
            SELECT SUM(LineTotal)
            FROM OrderDetails od
            WHERE od.OrderId = o.OrderId
        ), 0),
        o.TotalAmount = o.SubTotal - o.DiscountAmount
    FROM Orders o
    WHERE o.OrderId IN (
        SELECT OrderId FROM inserted
        UNION
        SELECT OrderId FROM deleted
    );
END;

DROP TRIGGER IF EXISTS TR_OrderDetails_SetUnitPrice

DROP TRIGGER IF EXISTS TR_Orders_UpdateTotal
select * from Orders
select * from OrderDetails


drop table OrderDetail
drop table Orders
