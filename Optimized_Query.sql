-- =============================================
-- WarehouseX: SQL Optimization (Activity 2)
-- =============================================

-- ORIGINAL UNOPTIMIZED QUERY:
-- SELECT p.ProductName, SUM(o.Quantity) AS TotalSold
-- FROM Orders o
-- JOIN Products p ON o.ProductID = p.ProductID
-- WHERE p.Category = 'Electronics'
-- GROUP BY p.ProductName
-- ORDER BY TotalSold DESC;

-- =============================================
-- OPTIMIZATION STRATEGIES APPLIED:
-- =============================================
-- 1. Indexing: Created non-clustered indexes on the Products and Orders tables.
--    - The index on Products(Category) significantly speeds up the WHERE clause filtering, 
--      and INCLUDE (ProductName, ProductID) prevents costly key lookups for the SELECT and JOIN.
--    - The index on Orders(ProductID) speeds up the JOIN process and INCLUDE (Quantity)
--      provides an immediate path for the SUM aggregation.
-- 2. Query Execution Plans: With these indexes, the SQL Engine will use Index Seeks rather
--    than Clustered Index Scans or full Table Scans, drastically reducing logical read operations.
-- 3. Query Restructuring: Swapping the primary FROM table to `Products` can give the SQL 
--    optimizer an immediate small dataset (only 'Electronics') before joining with millions of Orders.


-- Step 1: Apply Indexing to prevent bottlenecking table scans
CREATE NONCLUSTERED INDEX IX_Products_Category_Covering 
ON Products (Category)
INCLUDE (ProductName, ProductID);

CREATE NONCLUSTERED INDEX IX_Orders_ProductID_Covering 
ON Orders (ProductID)
INCLUDE (Quantity);

-- Step 2: The Optimized Query Execution
-- This query now leverages the covering indexes created above.
SELECT 
    p.ProductName, 
    SUM(o.Quantity) AS TotalSold
FROM 
    Products p
JOIN 
    Orders o ON p.ProductID = o.ProductID
WHERE 
    p.Category = 'Electronics'
GROUP BY 
    p.ProductName
ORDER BY 
    TotalSold DESC;
