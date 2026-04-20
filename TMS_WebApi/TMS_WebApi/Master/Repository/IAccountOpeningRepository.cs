using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAccountOpeningRepository
    {
           Task<InsertResult> CreateAsync(MasterAccountOpening accountOpening);

      Task<Result> UpdateAsync(MasterAccountOpening accountOpening);


        Task<IEnumerable<AccountOpeningDetail>> GetAllAsync(
     AccountOpeningRequest request);



    Task<ResultList<dynamic>> GetAutoCompleteLocationList(string LocationCode, string OwnershipTypeId);
        Task<ResultList<dynamic>> GetAutoCompleteAccountList(string accountCode, long locationId);



    }
}
