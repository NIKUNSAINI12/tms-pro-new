
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IMenuRepository : IDisposable
    {

        Task<ResultList<NameValue>> GetSubModulesByModuleId(int moduleId);
        Task<ResultList<MasterMenu>> GetByRoleId(byte roleId, long companyId);

        Task<ResultList<MasterMenu>> GetByUserId(long userId, long companyId);
        Task<InsertResult> UpdateAccess(MenuAccessDTO obj);


    }


}
