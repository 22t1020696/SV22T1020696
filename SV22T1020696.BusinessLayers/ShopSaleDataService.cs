using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SV22T1020696.Models.Sales;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics.Eventing.Reader;
namespace SV22T1020696.BusinessLayers
{
    public class ShopSaleDataService
    {
        private readonly string _connectionString;

        public ShopSaleDataService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("LiteCommerceDB")
                ?? throw new System.Exception("Connection string is null");
        }

        // =================== Thêm đơn hàng ===================
        public async Task<int> AddOrderAsync(Order order)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
INSERT INTO Orders (CustomerID, DeliveryProvince, DeliveryAddress, OrderTime, Status)
VALUES (@CustomerID, @DeliveryProvince, @DeliveryAddress, @OrderTime, @Status);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";
            return await connection.ExecuteScalarAsync<int>(sql, order);
        }

        // =================== Thêm chi tiết đơn hàng ===================
        public async Task AddDetailAsync(OrderDetailViewInfo detail)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
INSERT INTO OrderDetails (OrderID, ProductID, Quantity, SalePrice)
VALUES (@OrderID, @ProductID, @Quantity, @SalePrice);
";
            await connection.ExecuteAsync(sql, detail);
        }

        // =================== Lấy thông tin đơn hàng ===================
        public async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
SELECT o.OrderID, o.OrderTime, o.Status, o.CustomerID,
       c.CustomerName, c.ContactName AS CustomerContactName, c.Email AS CustomerEmail, c.Address AS CustomerAddress,
       o.DeliveryAddress, o.DeliveryProvince
FROM Orders o
JOIN Customers c ON o.CustomerID = c.CustomerID
WHERE o.OrderID = @OrderID;
";
            var order = await connection.QuerySingleOrDefaultAsync<OrderViewInfo>(sql, new { OrderID = orderID });
            if (order != null)
            {
                order.Details = await ListDetailsAsync(orderID);
            }
            return order;
        }

        // =================== Danh sách chi tiết đơn hàng ===================
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
SELECT od.OrderID, od.ProductID, od.Quantity, od.SalePrice,
       p.ProductName, p.Unit, p.Photo
FROM OrderDetails od
INNER JOIN Products p ON od.ProductID = p.ProductID
WHERE od.OrderID = @OrderID;
";

            var details = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { OrderID = orderID });
            return details.AsList();
        }

        // =================== Lấy danh sách tất cả đơn hàng của khách hàng ===================
        public async Task<List<OrderViewInfo>> ListOrdersByCustomerAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
SELECT o.OrderID, o.OrderTime, o.Status,
       o.DeliveryAddress, o.DeliveryProvince
FROM Orders o
WHERE o.CustomerID = @CustomerID
ORDER BY o.OrderTime DESC;
";
            var orders = await connection.QueryAsync<OrderViewInfo>(sql, new { CustomerID = customerID });
            return orders.AsList();
        }
    }
}