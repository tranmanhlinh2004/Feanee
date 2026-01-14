CREATE TRIGGER trg_Insert_Staff_From_Account
ON Account
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Staff (Fullname, Email, Phone, Role_id, IsActive)
    SELECT 
        Fullname,
        Email,
        Phone,
        Role_id,
        IsActive
    FROM inserted;
END;



ALTER TRIGGER trg_Staff_UpdateRole
ON dbo.Staff
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE a
    SET a.Role_id = i.Role_id
    FROM Account a
    JOIN inserted i ON a.Email = i.Email;
END;

SELECT name, is_disabled
FROM sys.triggers
WHERE parent_id = OBJECT_ID('dbo.Staff');
UPDATE Staff
SET Role_id = 2
WHERE Email = 'nam07@gmail.com';
SELECT Role_id
FROM Account
WHERE Email = 'nam07@gmail.com';

DROP TRIGGER trg_Staff_UpdateRole

select * from Staff


CREATE TRIGGER trg_UpdateTotalAmount
ON OrderDetail
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE Orders
    SET TotalAmount = (
        SELECT ISNULL(SUM(TotalPrice), 0)
        FROM OrderDetail
        WHERE Order_id = Orders.Order_id
    )
    WHERE Order_id IN (
        SELECT DISTINCT Order_id FROM inserted
        UNION
        SELECT DISTINCT Order_id FROM deleted
    );
END;


SELECT 
    fk.name AS TenKhoaNgoai,
    OBJECT_NAME(fk.parent_object_id) AS BangCon,
    c1.name AS CotBangCon,
    OBJECT_NAME(fk.referenced_object_id) AS BangCha,
    c2.name AS CotBangCha
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc 
    ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.columns c1 
    ON fkc.parent_object_id = c1.object_id 
   AND fkc.parent_column_id = c1.column_id
INNER JOIN sys.columns c2 
    ON fkc.referenced_object_id = c2.object_id 
   AND fkc.referenced_column_id = c2.column_id
WHERE OBJECT_NAME(fk.referenced_object_id) = 'Orders';
