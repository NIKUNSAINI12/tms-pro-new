using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAirportRepository
    {
        Task<InsertResult> CreateAsync(MasterAirport airportMaster);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterAirport>> GetByIdAsync(byte AirportId, short CompanyId);
        Task<Result> UpdateAsync(MasterAirport airportMaster);

    }
}
