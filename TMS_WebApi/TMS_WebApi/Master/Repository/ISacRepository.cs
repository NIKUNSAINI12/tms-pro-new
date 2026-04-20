using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ISacRepository
    {
        //Task<ResultList<MasterSac>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
        int pageSize = 10,
        DateTime? startDate = null,
        DateTime? endDate = null);

        Task<ResultById<MasterSac>> GetById(byte id);

        Task<InsertResult> Insert(MasterSac objMasterSac);

        Task<InsertResult> Update(MasterSac objMasterSac);
        public bool IsSacNameAvailable(string sacName, byte sacId);
        public bool IsSacCodeAvailable(string sacCode, byte sacId);

        //Not used
        public IEnumerable<ServiceTypeToSacMapping> GetServiceTypeToSacMapping();
        public IEnumerable<AutoCompleteResult> GetSacList();

        Task<InsertResult> ServiceTypeToSacMappingAsync(IEnumerable<ServiceTypeToSacMapping> objServiceTypeToSacMapping);



        Task<InsertResult> TransportModeToServiceMappingAsync(IEnumerable<TransportModeToServiceMapping> objTransportModeToServiceMapping);


        //
        Task<Result<List<ServiceTypeToSacMapping>>> GetServiceTypeToSacMappingg();

        //
        Task<Result<List<TransportModeToServiceMapping>>> GetTransportModeServiceTypeMapping();





    }
}
