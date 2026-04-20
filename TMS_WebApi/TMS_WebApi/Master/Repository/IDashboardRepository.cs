using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IDashboardRepository
    {
      Task<ResultById<dynamic>> GetMasterDashboardStats(
     long? companyId,
     long? locationId,
     long? userId,
     DateTime? fromDate = null,
     DateTime? toDate = null);
    }
}
