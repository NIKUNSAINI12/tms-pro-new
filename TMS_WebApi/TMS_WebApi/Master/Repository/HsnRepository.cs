using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class HsnRepository : IHsnRepository
    {
        public async Task<ResultList<MasterHsn>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageIndex", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", searchText, DbType.String, size: 100);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var hsns = DataBaseFactory.QuerySP<MasterHsn>("Usp_HSN_GetAll", dynamicParameters, "HSN Master - GetAll");
            var hsnList = hsns.ToList();

            return new ResultList<MasterHsn>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = hsnList
            };
        }

        public async Task<ResultById<MasterHsn>> GetById(byte id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@HsnId", id, DbType.Byte);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var hsn = DataBaseFactory.QuerySP<MasterHsn>("Usp_HSN_GetDetailById", dynamicParameters, "HSN Master - GetById").FirstOrDefault();

            return new ResultById<MasterHsn>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = hsn
            };
        }

        public async Task<InsertResult> Insert(MasterHsn objMasterHsn)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlMasterHsn", XmlUtility.XmlSerializeToString(objMasterHsn), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@HsnId", dbType: DbType.Byte, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_HSN_Insert", dynamicParameters, "HSN Master - Insert");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@HsnId"),
            };
        }

        public async Task<InsertResult> Update(MasterHsn objMasterHsn)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlMasterHsn", XmlUtility.XmlSerializeToString(objMasterHsn), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@HsnId", dbType: DbType.Byte, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_HSN_Update", dynamicParameters, "HSN Master - Update");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@HsnId"),
            };
        }
    }
}
