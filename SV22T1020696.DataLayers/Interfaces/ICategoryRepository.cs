// Sửa lại cho đúng thư mục chứa nó
using SV22T1020696.Models.Catalog;
using SV22T1020696.Models.Common;

namespace SV22T1020696.DataLayers.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    
    {
        Task<PagedResult<Category>> ListAsync(string searchValue = "");
    }
}