using TMSWebAPI.Models;
using System;
using System.Collections.Generic;

namespace TMSWebAPI.Repository
{
    public interface IReceiverRepository : IDisposable
    {
        //Task<ResultList<MasterReceiver>> GetAllAsync();
        Task<ResultList<MasterReceiver>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);        Task<ResultById<MasterReceiver>> GetByIdAsync(short id);
        Task<InsertResult> InsertAsync(MasterReceiver objMasterReceiver);
        Task<Result> UpdateAsync(MasterReceiver objMasterReceiver);
        }
}