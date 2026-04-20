using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IFlightRepository
    {
        Task<InsertResult> CreateAsync(MasterFlight flight);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageIndex = 1, int pageSize = 10);
        Task<ResultById<MasterFlight>> GetByIdAsync(short FlightId);
        Task<Result> UpdateAsync(MasterFlight flight);

        Task<ResultList<FlightDetail>> GetFlightDetailAsync(short FlightId);

    }
}
