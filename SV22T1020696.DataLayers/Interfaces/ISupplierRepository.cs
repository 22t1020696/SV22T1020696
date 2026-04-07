using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;

namespace SV22T1020696.DataLayers.Interfaces
{
    // Thêm kế thừa IGenericRepository để có các hàm CRUD
    public interface ISupplierRepository : IGenericRepository<Supplier>
    {
        Task<PagedResult<Supplier>> ListAsync(string searchValue = "");
    }
}