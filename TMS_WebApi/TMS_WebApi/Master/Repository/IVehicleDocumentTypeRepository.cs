using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IVehicleDocumentTypeRepository
    {
        Task<ResultList<MasterVehicleDocumentType>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null, long? companyId = null);
        Task<ResultById<MasterVehicleDocumentType>> GetById(short vehicleDocumentId);
        Task<InsertResult> create(MasterVehicleDocumentType vehicleDocument);
        Task<Result> Update(MasterVehicleDocumentType vehicleDocument);
    }


}
