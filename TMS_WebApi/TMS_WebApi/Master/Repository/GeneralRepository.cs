using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Data;
using static Dapper.SqlMapper;

namespace TMSWebAPI.Repository
{
    public class GeneralRepository : IGeneralRepository
    {
        public async Task<Result> IsValueAvailableAsync(string userId, string fieldName, string fieldValue, string? generalId = null, string? referenceId = null, long? CompanyId = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();


            dynamicParameters.Add("@UserId", (object)userId, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@FieldName", (object)fieldName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@FieldValue", (object)fieldValue, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CompanyId", CompanyId, DbType.Int64);

            if (!string.IsNullOrEmpty(generalId))
            {
                dynamicParameters.Add("@GeneralId", (object)generalId, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            }

            if (!string.IsNullOrEmpty(referenceId))
            {
                dynamicParameters.Add("@ReferenceId", (object)referenceId, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            }

            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@IsAvailable", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_General_IsValueAvailable", dynamicParameters);

            return new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                IsAvailable = dynamicParameters.Get<bool>("@IsAvailable"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }



        //public async Task<Result> IsValueAvailableAsync(string userId, string fieldName, string fieldValue, string? generalId = null)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();


        //    dynamicParameters.Add("@UserId", (object)userId, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@FieldName", (object)fieldName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@FieldValue", (object)fieldValue, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());



        //    if (!string.IsNullOrEmpty(generalId))
        //    {
        //        dynamicParameters.Add("@GeneralId", (object)generalId, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

        //    }

        //    dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
        //    dynamicParameters.Add("@IsAvailable", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

        //    DataBaseFactory.QuerySP("Usp_General_IsValueAvailable", dynamicParameters);

        //    return new Result
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        IsAvailable = dynamicParameters.Get<bool>("@IsAvailable"),
        //        Message = dynamicParameters.Get<string>("@Message")
        //    };
        //}


        //public IEnumerable<MasterGeneral> GetCodeTypeListAsync()
        //{
        //    return DataBaseFactory.QuerySP<MasterGeneral>("Usp_MasterGeneral_GetCodeType", (object)null, "General Master - GetCodeTypeList");
        //}

        public async Task<ResultList<MasterGeneral>> GetCodeTypesListAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchTerm", searchTerm, DbType.String);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var codeTypeList = DataBaseFactory
                .QuerySP<MasterGeneral>("Usp_MasterGeneral_GetAllCodeTypeList", dynamicParameters, "GetAllCodeTypeList")
                .ToList();

            return new ResultList<MasterGeneral>
            {
                List = codeTypeList,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount")
            };
        }




        public async Task<ResultList<MasterGeneral>> GetListBasedOnCodeTypeAsync(
      string codeTypeId,
      int pageNumber = 1,
      int pageSize = 10,
      string? searchTerm = null,
      DateTime? startDate = null,
      DateTime? endDate = null, long? CompanyId = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CodeTypeId", codeTypeId, DbType.Int16);
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchTerm", searchTerm, DbType.String);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", CompanyId, DbType.Int64);

            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var masterGeneralList = DataBaseFactory
                .QuerySP<MasterGeneral>("Usp_MasterGeneral_GetListBasedOnCodeType", dynamicParameters, "GetListBasedOnCodeType")
                .ToList();

            return new ResultList<MasterGeneral>
            {
                List = masterGeneralList,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount")
            };
        }



        public async Task<InsertResult> CreateMasterGeneralAsync(MasterGeneral masterGeneralObj)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlGeneral", (object)XmlUtility.XmlSerializeToString((object)masterGeneralObj), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@GeneralId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterGeneral_Insert", (object)dynamicParameters, "MasterGeneral_Insert");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long>("@GeneralId")
            };

            return result;
        }


        public async Task<Result> UpdateMasterGeneralAsync(MasterGeneral masterGeneralObj)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlGeneral", (object)XmlUtility.XmlSerializeToString((object)masterGeneralObj), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterGeneral_Update", (object)dynamicParameters, "MasterGeneral_Update");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }


        public async Task<Result> IsValueAvailableInLSPGeneralAsync(string codeDescription, string codeTypeId, string? codeId)
        {

            if (codeId == null)
            {
                codeId = 0.ToString();
            }

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CodeDescription", (object)codeDescription, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CodeTypeId", (object)codeTypeId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CodeId", (object)codeId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CodeId", (object)codeId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsAvailable", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterGeneral_IsValueAvailableInLSPGeneral", (object)dynamicParameters, "MasterGeneral_IsValueAvailable");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                IsAvailable = dynamicParameters.Get<bool>("@IsAvailable"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }


        public async Task<ResultById<MasterGeneral>> GetMasterGeneralByIdAsync(string codeId, string codeTypeId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@CodeId", (object)codeId, DbType.Int16);
            dynamicParameters.Add("@CodeTypeId", (object)codeTypeId, DbType.Int16);

            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            var masterGeneral = DataBaseFactory.QuerySP<MasterGeneral>("Usp_MasterGeneral_GetById", dynamicParameters, "MasterGeneral - GetById").FirstOrDefault();

            var result = new ResultById<MasterGeneral>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = masterGeneral
            };

            return result;
        }





        public async Task<ResultList<NameValue>> GetDdlListBasedOnCodeTypeAsync(string codeTypeId, long? CompanyId = 0)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CodeTypeId", codeTypeId, DbType.Int16, ParameterDirection.Input);

            dynamicParameters.Add("@CompanyId", CompanyId, DbType.Int64);

            var masterGeneralList = DataBaseFactory.QuerySP<NameValue>(
                "Usp_MasterGeneral_GetByIdList", dynamicParameters, "MasterGeneral - GetByIdList"
            ).ToList();

            var result = new ResultList<NameValue>
            {
                IsSuccessfull = masterGeneralList.Count > 0,
                Message = masterGeneralList.Count > 0 ? "Successfully fetched list" : "No list record found.",
                List = masterGeneralList
            };

            return result;
        }


        public async Task<ResultList<NameValue>> GetDdlListAsync(string fieldName, int? referenceId, bool? extraColumnNeed, long? companyId)  // NEW parameter)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@FieldName", (object)fieldName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@ReferenceId", (object)referenceId, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsExtraColumnsOrder", (object)extraColumnNeed, new DbType?(DbType.Boolean), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CompanyId", companyId, DbType.Int64);  // NEW parameter

            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            var list = DataBaseFactory.QuerySP<NameValue>("Usp_General_GetDropdownList", dynamicParameters, "Usp_General_GetDropdownList").ToList();

            var result = new ResultList<NameValue>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = list
            };

            return result;
        }




    }
}
