// Repository/IUserCompanyMappingRepository.cs
using TMSWebAPI.Models;
using System.Threading.Tasks;

namespace TMSWebAPI.Repository
{
    public interface IUserCompanyMappingRepository
    {
        //Task<ResultList<MasterUserCompanyMapping>> GetAllAsync();
        Task<ResultList<MasterUserCompanyMapping>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<UserCompanyMappingDetail>> GetByIdAsync(short userId);
        Task<Result> UpdateAsync(UserCompanyMappingUpdate objUserCompanyMapping);
    }
}