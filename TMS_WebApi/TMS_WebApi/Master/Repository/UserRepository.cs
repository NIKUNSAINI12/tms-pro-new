using TMSWebAPI.Models;
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using System.Net;
using static System.Net.WebRequestMethods;
using static TMSWebAPI.Models.KYCVerifiedModel;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using static TMSWebAPI.Models.MasterUser;
using System.Linq;


namespace TMSWebAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        public dynamic GetUserDetailsByUserId(int userId)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@UserId", userId);

                var userDetails = DataBaseFactory.QuerySP<dynamic>("Usp_MasterUser_GetByUserId", param, "Get User By UserId").FirstOrDefault();

                return userDetails;
            }
            catch (Exception)
            {
                return null;
            }
        }





        public UserMasterModel GetByUserName(string companyCode,string userName, string password)
        { 
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CompanyCode", companyCode, DbType.String); // Add this
            dynamicParameters.Add("@UserName", (object)userName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Password", (object)password, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            return DataBaseFactory.QuerySP<UserMasterModel>("Usp_MasterUser_GetByUserName", (object)dynamicParameters, "User Master - GetByUserName").FirstOrDefault<UserMasterModel>();
        }

       
        
        // Create user

        public async Task<InsertResult> CreateUserAsync(UserMaster user)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlUser", (object)XmlUtility.XmlSerializeToString((object)user), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@UserId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterUser_Insert", dynamicParameters, "Insert User");
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long>("@UserId"),
            };

            return result;
        }



        // In UserRepository.cs
        public async Task<Result> ChangePasswordAsync(long userId, string newPassword, string oldPassword, long updateByUserId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@UserId", userId, DbType.Int64);
            dynamicParameters.Add("@OldPassword", oldPassword, DbType.String);
            dynamicParameters.Add("@NewPassword", newPassword, DbType.String);
            dynamicParameters.Add("@UpdateBy", updateByUserId, DbType.Int64);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterUser_ChangePassword", dynamicParameters, "Change Password");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<Result> UpdateUserAsync(UserMaster user)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // If password is empty, set it to NULL so the stored procedure retains the old password
            if (string.IsNullOrWhiteSpace(user.Password))
            {
                user.Password = null;
            }
            dynamicParameters.Add("@XmlUser", XmlUtility.XmlSerializeToString(user), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            DataBaseFactory.QuerySP("Usp_MasterUser_Update", dynamicParameters, "Update User");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }


        // In UserRepository.cs
        // In UserRepository.cs

        public async Task<ResultList<UserListViewModel>> GetAllUsersAsync(
        int pageNumber = 1,
        int pageSize = 10,
        long userId = 0,
        string? searchTerm = null,
        DateTime? startDate = null,
        DateTime? endDate = null,long? decryptedCompanyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@userId", userId, DbType.Int64);
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchTerm", searchTerm, DbType.String);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", decryptedCompanyId, DbType.Int64);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var userList = DataBaseFactory
                .QuerySP<UserListViewModel>("Usp_MasterUser_GetAll", dynamicParameters, "GetAll Users")
                .ToList();

            return new ResultList<UserListViewModel>
            {
                List = userList,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount")
            };
        }
        //public async Task<ResultById<UserMaster>> GetUserByIdAsync(string userId)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    dynamicParameters.Add("@UserId", userId, DbType.Int64);
        //    dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
        //    dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
        //    var user = DataBaseFactory.QuerySP<UserMaster>("Usp_LSP_MasterUser_GetById", dynamicParameters, "GetUserById").FirstOrDefault();

        //    return new ResultById<UserMaster>
        //    {
        //        Data = user,
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        Message = dynamicParameters.Get<string>("@Message")
        //    };
        //}



        public async Task<ResultById<UserMaster>> GetUserByIdAsync(short userId)
        {
            var dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@UserId", userId, DbType.Int16); // SP expects SMALLINT
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            var user = DataBaseFactory.QuerySP<UserMaster>("Usp_MasterUser_GetById", dynamicParameters, "GetUserById").FirstOrDefault();

            return new ResultById<UserMaster>
            {
                
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = user,
            };
        }



        public async Task<RefreshTokenModel> GetRefreshTokenAsync(int userId, string refreshToken)
        {
            var param = new DynamicParameters();
            param.Add("@UserId", userId);
            param.Add("@Token", refreshToken);

            var token = DataBaseFactory.QuerySP<RefreshTokenModel>("Usp_Auth_RefreshToken_Get", param, "Get RefreshToken").FirstOrDefault();
            return token;
        }

        public async Task<bool> InsertRefreshTokenAsync(RefreshTokenModel refreshToken)
        {
            var param = new DynamicParameters();
            param.Add("@UserId", refreshToken.UserId);
            param.Add("@Token", refreshToken.Token);
            param.Add("@Expiration", refreshToken.Expiration);

            DataBaseFactory.QuerySP("Usp_Auth_RefreshToken_Insert", param, "Insert RefreshToken");
            return true;
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
        {
            var param = new DynamicParameters();
            param.Add("@Token", refreshToken);

            DataBaseFactory.QuerySP("Usp_Auth_RefreshToken_Revoke", param, "Revoke RefreshToken");
            return true;
        }


        //Validate Company Code
        public async Task<ResultById<int?>> ValidateCompanyCodeAsync(string companyCode)
        {
            var dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@CompanyCode", companyCode, DbType.String);
            dynamicParameters.Add("@IsValid", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            dynamicParameters.Add("@CompanyId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            // No resultset returned → use QuerySP<object> safely
            DataBaseFactory.QuerySP<object>(
                "Usp_ValidateCompanyCode",
                dynamicParameters,
                "ValidateCompanyCode"
            );

            return new ResultById<int?>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsValid"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = dynamicParameters.Get<int?>("@CompanyId")
            };
        }



    }
}