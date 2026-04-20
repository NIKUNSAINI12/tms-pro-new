using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICompanyRepository
    {
        Task<InsertResult> CreateCompanyAsync(CompanyMasterMst company);
        // Task<ResultList<dynamic>> GetAllCompanyAsync(int pageNumber = 1, int pageSize = 10, string? searchText = null);
        Task<ResultList<dynamic>> GetAllCompanyAsync(int pageNumber = 1,
             int pageSize = 10, string? searchText = null,
             DateTime? startDate = null,
         DateTime? endDate = null, long? decryptedCompanyId = null);
        Task<ResultById<CompanyMasterMst>> GetCompanyByIdAsync(string companyId);

        Task<Result> UpdateCompanyAsync(CompanyMasterMst company);



    }
}
