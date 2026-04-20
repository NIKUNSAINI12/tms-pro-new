using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAccountOpeningPartyRepository
    {
      Task<InsertResult> CreateAsync(MasterAccountOpeningParty accountOpeningParty);
     // Task<Result> UpdateAsync(MasterAccountOpeningParty accountOpeningParty);
        Task<IEnumerable<dynamic>> GetAllAsync(AccountOpeningPartyCreditDebitRequest request);
        Task<ResultList<dynamic>> GetAutoCompleteVendorList(
    string vendorCode,
    byte vendorTypeId);

        Task<ResultList<dynamic>> GetAutoCompleteUserList(string UserName, string UserTypeId = null);
        Task<ResultList<dynamic>> GetAutoCompleteDriverList(string driverName);
    }
}
