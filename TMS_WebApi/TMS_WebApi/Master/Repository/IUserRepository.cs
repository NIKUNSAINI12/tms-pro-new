using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Net;
using static TMSWebAPI.Models.KYCVerifiedModel;
using static TMSWebAPI.Models.MasterUser;

namespace TMSWebAPI.Repository
{
    public interface IUserRepository
    {
        dynamic GetUserDetailsByUserId(int userId);
        UserMasterModel GetByUserName(string companyCode, string userName, string password);
        Task<InsertResult> CreateUserAsync(UserMaster user);
        Task<Result> UpdateUserAsync(UserMaster user);

        Task<ResultList<UserListViewModel>> GetAllUsersAsync(
         int pageNumber = 1,
         int pageSize = 10,
         long userId = 0,
         string? searchTerm = null,
         DateTime? startDate = null,
         DateTime? endDate = null, long? decryptedCompanyId = null);
        Task<ResultById<UserMaster>> GetUserByIdAsync(short userId);
        // In IUserRepository.cs
        Task<Result> ChangePasswordAsync(long userId, string oldPassword, string newPassword, long updateByUserId);
        




        // Get refresh token info
        Task<RefreshTokenModel> GetRefreshTokenAsync(int userId, string refreshToken);

        // Insert new refresh token
        Task<bool> InsertRefreshTokenAsync(RefreshTokenModel refreshToken);

        // Revoke refresh token
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);

        //Validate company 
        Task<ResultById<int?>> ValidateCompanyCodeAsync(string companyCode);


    }


}
