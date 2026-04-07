using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.DataLayers.SQLServer
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new
            {
                searchValue = input.SearchValue ?? "",
                status = input.Status,
                fromTime = input.DateFrom,
                toTime = input.DateTo,
                offset = input.Offset,
                pageSize = input.PageSize
            };

            string sqlCount = @"SELECT COUNT(*)
                                FROM Orders o
                                JOIN Customers c ON o.CustomerID = c.CustomerID
                                WHERE (@searchValue = '' OR c.CustomerName LIKE '%' + @searchValue + '%')
                                AND (@status = 0 OR o.Status = @status)
                                AND (@fromTime IS NULL OR o.OrderTime >= @fromTime)
                                AND (@toTime IS NULL OR o.OrderTime <= @toTime)";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);
            // FIX: Thay ShippingAddress thành DeliveryAddress và bổ sung DeliveryProvince nếu cần
            string sqlData = @"
        SELECT o.*, 
               c.CustomerName, 
               c.Phone AS CustomerPhone, -- BỔ SUNG DÒNG NÀY ĐỂ HIỆN SĐT
               e.FullName AS EmployeeName, 
               s.ShipperName,
               ISNULL(SUM(od.Quantity * od.SalePrice), 0) AS TotalAmount
        FROM Orders o
        JOIN Customers c ON o.CustomerID = c.CustomerID
        LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
        LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
        LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
        WHERE (@searchValue = '' OR c.CustomerName LIKE '%' + @searchValue + '%')
        AND (@status = 0 OR o.Status = @status)
        AND (@fromTime IS NULL OR o.OrderTime >= @fromTime)
        AND (@toTime IS NULL OR o.OrderTime <= @toTime)
        GROUP BY o.OrderID, o.CustomerID, o.EmployeeID, o.OrderTime,
                 o.AcceptTime, o.ShippedTime, o.FinishedTime, o.Status,
                 o.ShipperID, o.DeliveryAddress, o.DeliveryProvince, 
                 c.CustomerName, c.Phone, -- BỔ SUNG c.Phone VÀO GROUP BY
                 e.FullName, s.ShipperName
        ORDER BY o.OrderTime DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            // int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);
            var data = await connection.QueryAsync<OrderViewInfo>(sqlData, parameters);

            return new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT o.*, 
                                  c.CustomerName,
                                  c.ContactName AS CustomerContactName,
                                  c.Email AS CustomerEmail,
                                  c.Phone AS CustomerPhone,
                                  c.Address AS CustomerAddress,
                                  e.FullName AS EmployeeName,
                                  s.ShipperName,
                                  s.Phone AS ShipperPhone
                           FROM Orders o
                           JOIN Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                           LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                           WHERE o.OrderID = @orderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }

        public async Task<int> AddAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            // FIX: Đổi ShippingAddress thành DeliveryAddress
            string sql = @"INSERT INTO Orders
                           (CustomerID, EmployeeID, OrderTime, AcceptTime, ShippedTime,
                            FinishedTime, Status, ShipperID, DeliveryAddress, DeliveryProvince)
                           VALUES
                           (@CustomerID, @EmployeeID, @OrderTime, @AcceptTime, @ShippedTime,
                            @FinishedTime, @Status, @ShipperID, @DeliveryAddress, @DeliveryProvince);
                           SELECT SCOPE_IDENTITY();";

            var id = await connection.ExecuteScalarAsync<long>(sql, data);
            return (int)id;
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            // FIX: Đổi ShippingAddress thành DeliveryAddress
            string sql = @"UPDATE Orders SET
                           CustomerID = @CustomerID,
                           EmployeeID = @EmployeeID,
                           OrderTime = @OrderTime,
                           AcceptTime = @AcceptTime,
                           ShippedTime = @ShippedTime,
                           FinishedTime = @FinishedTime,
                           Status = @Status,
                           ShipperID = @ShipperID,
                           DeliveryAddress = @DeliveryAddress,
                           DeliveryProvince = @DeliveryProvince
                           WHERE OrderID = @OrderID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        // ... Các hàm Delete, ListDetails giữ nguyên như code của bạn ...
        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"DELETE FROM Orders WHERE OrderID = @orderID";
            int rows = await connection.ExecuteAsync(sql, new { orderID });
            return rows > 0;
        }

        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"SELECT od.*, p.ProductName
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @orderID";
            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID });
            return data.ToList();
        }

        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"SELECT od.*, p.ProductName
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @orderID AND od.ProductID = @productID";
            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql, new { orderID, productID });
        }

        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO OrderDetails (OrderID, ProductID, Quantity, SalePrice)
                           VALUES (@OrderID, @ProductID, @Quantity, @SalePrice)";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE OrderDetails SET Quantity = @Quantity, SalePrice = @SalePrice
                           WHERE OrderID = @OrderID AND ProductID = @ProductID";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"DELETE FROM OrderDetails WHERE OrderID = @orderID AND ProductID = @productID";
            int rows = await connection.ExecuteAsync(sql, new { orderID, productID });
            return rows > 0;
        }
    }
}