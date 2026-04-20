using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class FlightRepository : IFlightRepository
    {
        public async Task<InsertResult> CreateAsync(MasterFlight flight)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlFlight", XmlUtility.XmlSerializeToString(flight), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            dynamicParameters.Add("@FlightId", dbType: DbType.Int16, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterFlight_Insert", dynamicParameters, "Insert Master Flight");

            return new InsertResult
            {
                Id = dynamicParameters.Get<short>("@FlightId"),
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageIndex = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageIndex, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 100);

            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
      //      dynamicParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var flightList = DataBaseFactory.QuerySP<dynamic>("Usp_MasterFlight_GetAll", dynamicParameters, "MasterFlight_GetAll").ToList();

            return new ResultList<dynamic>
            {
                List = flightList,
                TotalCount = /*dynamicParameters.Get<int>("@TotalCount")*/flightList.Count(),
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<ResultById<MasterFlight>> GetByIdAsync(short FlightId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@FlightId", FlightId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            var flight = DataBaseFactory.QuerySP<MasterFlight>("Usp_MasterFlight_GetDetailById", dynamicParameters, "MasterFlight_GetById").FirstOrDefault();

            return new ResultById<MasterFlight>
            {
                Data = flight,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<Result> UpdateAsync(MasterFlight flight)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlFlight", XmlUtility.XmlSerializeToString(flight), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            dynamicParameters.Add("@FlightId", dbType: DbType.Int16, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterFlight_Update", dynamicParameters, "Update Master Flight");

            return new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }


        public async Task<ResultList<FlightDetail>> GetFlightDetailAsync(short FlightId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@FlightId", FlightId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            var detailList = DataBaseFactory.QuerySP<FlightDetail>("Usp_MasterFlight_GetFlightDetail", dynamicParameters, "GetFlightDetail").ToList();

            return new ResultList<FlightDetail>
            {
                List = detailList,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }





    }
}
