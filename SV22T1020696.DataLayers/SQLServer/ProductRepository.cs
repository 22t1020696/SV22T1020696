using Microsoft.Data.SqlClient;
using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.Catalog;
using SV22T1020696.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace SV22T1020696.DataLayers.SQLServer
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            // 1. Khai báo tham số (Cần thêm minPrice và maxPrice để lọc giá)
            var parameters = new
            {
                searchValue = input.SearchValue ?? "",
                categoryID = input.CategoryID,
                supplierID = input.SupplierID,
                minPrice = input.MinPrice,
                maxPrice = input.MaxPrice,
                offset = input.Offset,
                pageSize = input.PageSize
            };

            // 2. Viết điều kiện WHERE dùng chung cho cả đếm và lấy dữ liệu
            // Chú ý: Dòng (@categoryID = 0 OR CategoryID = @categoryID) giúp lọc đúng loại hàng
            string whereCondition = @"
        WHERE (@searchValue = '' OR ProductName LIKE '%' + @searchValue + '%')
          AND (@categoryID = 0 OR CategoryID = @categoryID)
          AND (@supplierID = 0 OR SupplierID = @supplierID)
          AND (Price >= @minPrice)
          AND (@maxPrice <= 0 OR Price <= @maxPrice)";

            string sqlCount = $"SELECT COUNT(*) FROM Products {whereCondition}";

            string sqlData = $@"SELECT *
                        FROM Products
                        {whereCondition}
                        ORDER BY ProductName
                        OFFSET @offset ROWS
                        FETCH NEXT @pageSize ROWS ONLY";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);
            var data = await connection.QueryAsync<Product>(sqlData, parameters);

            return new PagedResult<Product>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT * FROM Products WHERE ProductID = @productID";

            return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { productID });
        }

        public async Task<int> AddAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Products
                   (ProductName, SupplierID, CategoryID, Unit, Price, Photo, ProductDescription, IsSelling)
                   VALUES
                   (@ProductName, @SupplierID, @CategoryID, @Unit, @Price, @Photo, @ProductDescription, @IsSelling);
                   SELECT CAST(SCOPE_IDENTITY() AS INT);"; // Đổi @Description thành @ProductDescription

            var id = await connection.ExecuteScalarAsync<int>(sql, data);
            return id;
        }

        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Products SET
                   ProductName = @ProductName,
                   SupplierID = @SupplierID,
                   CategoryID = @CategoryID,
                   Unit = @Unit,
                   Price = @Price,
                   Photo = @Photo,
                   ProductDescription = @ProductDescription, -- Đổi tại đây
                   IsSelling = @IsSelling                     -- Nhớ thêm IsSelling nếu thiếu
                   WHERE ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<List<string>> ListUnitsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            // Lấy danh sách duy nhất các đơn vị đang có trong bảng Products 
            // Hoặc lấy từ một bảng chuyên quản lý Đơn vị (Units) nếu có
            string sql = "SELECT DISTINCT Unit FROM Products WHERE Unit IS NOT NULL AND Unit <> ''";
            var data = await connection.QueryAsync<string>(sql);
            return data.ToList();
        }

        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Products WHERE ProductID = @productID";

            int rows = await connection.ExecuteAsync(sql, new { productID });
            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM OrderDetails
                           WHERE ProductID = @productID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { productID });

            return count > 0;
        }

        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE ProductID = @productID
                           ORDER BY DisplayOrder";

            var data = await connection.QueryAsync<ProductAttribute>(sql, new { productID });
            return data.ToList();
        }

        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE AttributeID = @attributeID";

            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(sql, new { attributeID });
        }

        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductAttributes
                           (ProductID, AttributeName, AttributeValue, DisplayOrder)
                           VALUES
                           (@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                           SELECT SCOPE_IDENTITY();";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductAttributes SET
                           AttributeName = @AttributeName,
                           AttributeValue = @AttributeValue,
                           DisplayOrder = @DisplayOrder
                           WHERE AttributeID = @AttributeID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductAttributes
                           WHERE AttributeID = @attributeID";

            int rows = await connection.ExecuteAsync(sql, new { attributeID });
            return rows > 0;
        }

        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE ProductID = @productID
                           ORDER BY DisplayOrder";

            var data = await connection.QueryAsync<ProductPhoto>(sql, new { productID });
            return data.ToList();
        }

        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE PhotoID = @photoID";

            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(sql, new { photoID });
        }

        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductPhotos
                           (ProductID, Photo, Description, DisplayOrder, IsHidden)
                           VALUES
                           (@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                           SELECT SCOPE_IDENTITY();";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductPhotos SET
                           Photo = @Photo,
                           Description = @Description,
                           DisplayOrder = @DisplayOrder,
                           IsHidden = @IsHidden
                           WHERE PhotoID = @PhotoID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductPhotos
                           WHERE PhotoID = @photoID";

            int rows = await connection.ExecuteAsync(sql, new { photoID });
            return rows > 0;
        }
    }
}
