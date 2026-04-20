using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteCustomerList(string customerCode, byte companyId);
        //Task<ResultList<dynamic>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
        int pageSize = 10,
        DateTime? startDate = null,
        DateTime? endDate = null, int? decryptedCompanyId = null);
        Task<ResultById<MasterCustomer>> GetById(short id);
        Task<InsertResult> Insert(MasterCustomer objMasterCustomer);
        Task<Result> Update(MasterCustomer objMasterCustomer);
        Task<bool> IsCustomerNameAvailableAsync(string customerName, short customerId);

        Task<string> GetModuleRuleByIdAndRuleIdAsync(byte moduleId, short ruleId);
        Task<ResultList<dynamic>> VendorList(long? user = null);
        Task<ResultList<dynamic>> CustomerGrouplist(long? companyid = null);
        Task<ResultById<dynamic>> GetByIdAsync(int customerId);
    }
}
