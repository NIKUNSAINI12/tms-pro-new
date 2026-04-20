using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IRequestLogRepository
    {
        Task<InsertResult> InsertRequestLogAsync(RequestLog requestLog);
    }
}
