SELECT * FROM CartItems
select * from Carts

select * from Orders
select * from OrderDetails


DROP TRIGGER TRG_UpdateCartSubtotal;
GO



ALTER TABLE Orders ADD FullName nvarchar(max);
ALTER TABLE Orders ADD Phone nvarchar(max);
ALTER TABLE Orders ADD Address nvarchar(max);
ALTER TABLE Orders ADD Status nvarchar(max);


ALTER TABLE Orders
ADD CONSTRAINT DF_Orders_OrderCode
DEFAULT ('ORD' + CONVERT(varchar, GETDATE(), 112))
FOR OrderCode;


ALTER TABLE Orders
ALTER COLUMN OrderCode NVARCHAR(50) NULL;


SELECT * 
FROM OrderDetails
ORDER BY OrderDetailId DESC;
