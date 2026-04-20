//namespace TMSWebAPI.Master.Repository
//{
//    public interface IVendorMasterRepository
//    {
//    }
//}

using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IVendorRepository
    {
        Task<InsertResult> CreateVendorAsync(VendorMaster vendor);
        Task<ResultList<dynamic>> GetAllVendorAsync(string? SearchText, int pageNumber = 1,
                 int pageSize = 10,
                 DateTime? startDate = null,
                 DateTime? endDate = null, long? companyId = null);
        //Task<ResultById<VendorMaster>> GetVendorByIdAsync(string vendorId);
        Task<Result> UpdateVendorAsync(VendorMaster vendor);

        Task<ResultById<VendorMaster>> GetVendorByIdAsync(string vendorId);
    }
}

