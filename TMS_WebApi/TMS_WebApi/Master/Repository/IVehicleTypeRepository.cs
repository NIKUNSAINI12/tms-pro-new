using TMSWebAPI.Models;
using TMSWebAPI.Repository;

//Repository / IVehicleTypeRepository.cs
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IVehicleTypeRepository
    {
        Task<ResultList<dynamic>> GetAllAsync(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, DateTime? startDate = null, DateTime? endDate = null, long? companyId = null);
        Task<ResultById<MasterVehicleType>> GetByIdAsync(byte VehicleTypeId);
        Task<InsertResult> InsertAsync(MasterVehicleType vehicleType);
        Task<UpdateResult> UpdateAsync(MasterVehicleType vehicleType);
    }
}