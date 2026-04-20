using System.ComponentModel.Design;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ILaneRepository
    {

        Task<Result<List<LaneDetail>>> GetLaneListAsync(short customerId, bool? isActive,byte companyId= 1 );
        Task<InsertResult> InsertLaneAsync(long CompanyId, long CustomerId, Lane lane);


    }
}
