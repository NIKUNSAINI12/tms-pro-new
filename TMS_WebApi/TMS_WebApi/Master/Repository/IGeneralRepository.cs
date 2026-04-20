using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IGeneralRepository
    {
        Task<Result> IsValueAvailableAsync(string userId, string fieldName, string fieldValue, string? generalId = null, string? referenceId = null, long? CompanyId = null);
        // public Task<Result> IsValueAvailableAsync(string userId, string fieldName, string fieldValue, string? generalId = null);


        public Task<ResultList<MasterGeneral>> GetCodeTypesListAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? searchTerm = null,
        DateTime? startDate = null,
        DateTime? endDate = null);


        public Task<ResultList<MasterGeneral>> GetListBasedOnCodeTypeAsync(
     string codeTypeId,
     int pageNumber = 1,
     int pageSize = 10,
     string? searchTerm = null,
     DateTime? startDate = null,
     DateTime? endDate = null, long? CompanyId = null);



        public Task<InsertResult> CreateMasterGeneralAsync(MasterGeneral masterGeneralObj);

        public Task<Result> UpdateMasterGeneralAsync(MasterGeneral masterGeneralObj);

        public Task<Result> IsValueAvailableInLSPGeneralAsync(string codeDescription, string codeTypeId, string? codeId);

        public Task<ResultById<MasterGeneral>> GetMasterGeneralByIdAsync(string codeId, string codeTypeId);

        public Task<ResultList<NameValue>> GetDdlListBasedOnCodeTypeAsync(string codeTypeId, long? CompanyId = 0);

        //public Task<ResultList<NameValue>> GetDdlListAsync(string fieldName, int? referenceId);

        public Task<ResultList<NameValue>> GetDdlListAsync(string fieldName, int? referenceId, bool? extraColumnNeed, long? companyId);  // NEW parameter);

    }
}
