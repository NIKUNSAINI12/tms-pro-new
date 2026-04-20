using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICustomerGroupRepository
    {

        Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
                     int pageSize = 10,
                     DateTime? startDate = null,
                     DateTime? endDate = null, long? companyid = null);
        Task<ResultById<MasterCustomerGroup>> GetById(string id);
        Task<InsertResult> Insert(MasterCustomerGroup objMasterCustomerGroup);
        Task<Result> Update(MasterCustomerGroup objMasterCustomerGroup);
    }
}
