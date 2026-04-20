using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class SacRepository : ISacRepository
    {
        public async Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
        int pageSize = 10,
        DateTime? startDate = null,
        DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 100);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var sacs = DataBaseFactory.QuerySP<dynamic>("Usp_MasterSac_GetAll", dynamicParameters, "SAC Master - GetAll");
            var sacList = sacs.ToList();

            return new ResultList<dynamic>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = sacList
            };
        }
 
        public async Task<ResultById<MasterSac>> GetById(byte id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@SacId", id, DbType.Byte);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var sac = DataBaseFactory.QuerySP<MasterSac>("Usp_MasterSac_GetById", dynamicParameters, "SAC Master - GetById").FirstOrDefault();

            return new ResultById<MasterSac>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = sac
            };
        }

        public async Task<InsertResult> Insert(MasterSac objMasterSac)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlSac", XmlUtility.XmlSerializeToString(objMasterSac), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@SacId", dbType: DbType.Byte, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterSac_Insert", dynamicParameters, "SAC Master - Insert");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@SacId"),
            };
        }

        public async Task<InsertResult> Update(MasterSac objMasterSac)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlSac", XmlUtility.XmlSerializeToString(objMasterSac), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            dynamicParameters.Add("@SacId", dbType: DbType.Byte, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterSac_Update", dynamicParameters, "SAC Master - Update");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@SacId"),
            };
        }



        public bool IsSacNameAvailable(string sacName, byte sacId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@SacId", (object)sacId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SacName", (object)sacName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsAvailable", (object)null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterSac_IsNameAvailable", (object)dynamicParameters, "Sac Master - IsSacNameAvailable");
            return dynamicParameters.Get<bool>("@IsAvailable");
        }

        public bool IsSacCodeAvailable(string sacCode, byte sacId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@SacId", (object)sacId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SacCode", (object)sacCode, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsAvailable", (object)null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterSac_IsCodeAvailable", (object)dynamicParameters, "Sac Master - IsSacCodeAvailable");
            return dynamicParameters.Get<bool>("@IsAvailable");
        }

        //For DDL GetServiceTypeToSacMapping ,It incurrent time notused
        public IEnumerable<ServiceTypeToSacMapping> GetServiceTypeToSacMapping()
        {
            return DataBaseFactory.QuerySP<ServiceTypeToSacMapping>("Usp_ServiceTypeToSacMapping_GetServiceTypeToSacMapping", (object)null, "ServiceTypeToSacMapping - GetServiceTypeToSacMapping");
        }
  

        public IEnumerable<AutoCompleteResult> GetSacList()
        {
            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterSac_GetSacList", (object)null, "Sac Master - GetSacList");
        }


        public async Task<InsertResult> ServiceTypeToSacMappingAsync(IEnumerable<ServiceTypeToSacMapping> objServiceTypeToSacMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Serialize the list to XML
            dynamicParameters.Add("@XmlServiceTypeToSacMapping",XmlUtility.XmlSerializeToString(objServiceTypeToSacMapping), DbType.Xml);

            // Output parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            // Call stored procedure
            DataBaseFactory.QuerySP("Usp_ServiceTypeToSacMapping", dynamicParameters, "ServiceTypeToSacMapping - Insert");

            // Return standardized result
            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }



        public async Task<InsertResult> TransportModeToServiceMappingAsync(IEnumerable<TransportModeToServiceMapping> objTransportModeToServiceMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Serialize list to XML
            dynamicParameters.Add("@XmlTransportModeToServiceMapping",XmlUtility.XmlSerializeToString(objTransportModeToServiceMapping),DbType.Xml);

            // Output parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            //dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            // Call stored procedure
          DataBaseFactory.QuerySP("Usp_TransportModeToServiceMapping", dynamicParameters, "TransportModeToServiceMapping - Insert");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
            };
        }


        public async Task<Result<List<ServiceTypeToSacMapping>>> GetServiceTypeToSacMappingg()
        {
            var result = new Result<List<ServiceTypeToSacMapping>>();

            try
            {
                var data = DataBaseFactory
                    .QuerySP<ServiceTypeToSacMapping>(
                        "Usp_ServiceTypeToSacMapping_GetServiceTypeToSacMapping",
                        null,
                        "ServiceTypeToSacMapping - GetAll")
                    .ToList();

                result.IsSuccessfull = true;
                result.Message = "Data fetched successfully";
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.IsSuccessfull = false;
                result.Message = ex.Message;
                result.Data = new List<ServiceTypeToSacMapping>();
            }

            return await Task.FromResult(result);
        }
    
        
        public async Task<Result<List<TransportModeToServiceMapping>>> GetTransportModeServiceTypeMapping()
        {
            var result = new Result<List<TransportModeToServiceMapping>>();

            try
            {
                var data = DataBaseFactory
                    .QuerySP<TransportModeToServiceMapping>(
                        "Usp_ServiceTypeToSacMapping_GetTransportModeToServiceMapping",
                        null,
                        "GetTransportModeToServiceMapping - GetAll")
                    .ToList();

                result.IsSuccessfull = true;
                result.Message = "Data fetched successfully";
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.IsSuccessfull = false;
                result.Message = ex.Message;
                result.Data = new List<TransportModeToServiceMapping>();
            }

            return await Task.FromResult(result);
        }

    }
}
