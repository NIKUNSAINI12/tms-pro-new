//namespace TMSWebAPI.Master.Repository
//{
//    public interface IRouteCityWiseRepository
//    {
//    }
//}


using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IRouteCityWiseRepository
    {
        Task<InsertResult> InsertAsync(MasterRouteCityWise routeMaster); // Combined Insert/Update
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterRouteCityWise>> GetByIdAsync(short RouteId);

        /// Raj Code
        Task<ResultById<MasterStandardRouteCharge>> StandardRouteChargeView(short routeId, int vehicleTypeId);
        Task<InsertResult> StandardRouteChargeUpdate(MasterStandardRouteCharge objStandardRouteCharge);
    }
}