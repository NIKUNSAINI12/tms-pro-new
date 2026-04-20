using Dapper;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class StateRepository : IStateRepository
    {
        public async Task<InsertResult> Create(MasterState masterState)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlState", (object)XmlUtility.XmlSerializeToString((object)masterState), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@StateId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterState_Insert", (object)dynamicParameters, "Insert MasterState");
            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@StateId"),
            };
        }
        public async Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            var masterStates = DataBaseFactory.QuerySP<dynamic>("Usp_MasterState_GetAll", dynamicParameters, "LSP_MasterState GetAll");
            var masterStateList = masterStates.ToList();
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = masterStateList
            };

            return result;
        }


        public async Task<ResultById<MasterState>> GetById(string stateId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@StateId", (object)stateId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            var masterState = DataBaseFactory.QuerySP<MasterState>("Usp_MasterState_GetById", dynamicParameters, "LSP_MasterState GetById").FirstOrDefault();
            var result = new ResultById<MasterState>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = masterState
            };
            return result;
        }


        public async Task<Result> Update(MasterState masterState)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlState", (object)XmlUtility.XmlSerializeToString((object)masterState), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterState_Update", (object)dynamicParameters, "LSP_MasterState Update");
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
            return result;
        }

        public CheckIsState CheckIsStateOrUnionTerritory(short stateId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@StateId", stateId, DbType.Int16);

            return DataBaseFactory
                .QuerySP<CheckIsState>(
                    "Usp_MasterState_CheckIsStateOrUnionTerritory",
                    parameters,
                    "State Master - CheckIsStateOrUnionTerritory")
                .FirstOrDefault();
        }

    }
}
