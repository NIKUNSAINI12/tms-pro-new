using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class RouteRepository : IRouteRepository
    {
        public async Task<InsertResult> CreateAsync(MasterRoute route)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlRoute", XmlUtility.XmlSerializeToString(route), DbType.Xml);
            dynamicParameters.Add("@RouteId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            DataBaseFactory.QuerySP("Usp_MasterRoute_Insert", dynamicParameters, "Insert Route");

            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short?>("@RouteId") ?? 0
            };
        }

         public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1,
         int pageSize = 10,
         DateTime? startDate = null,
         DateTime? endDate = null ,long? companyId = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@LoginCompanyId", (object)companyId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());



            var list = DataBaseFactory.QuerySP<dynamic>("Usp_MasterRoute_GetAll", dynamicParameters, "Route_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = list
            };
        }

        public async Task<ResultById<MasterRoute>> GetByIdAsync(short RouteId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@RouteId", RouteId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var resultData = DataBaseFactory.QueryMultipleSP<MasterRoute, MasterRouteDetail>("Usp_MasterRoute_GetById", dynamicParameters, "Route_GetById");
            MasterRoute masterRoute = resultData.Item1.FirstOrDefault();
            List<MasterRouteDetail> masterRouteDetails = resultData.Item2.ToList();

            // Assign detail into master
            if (masterRoute != null)
            {
                masterRoute.RouteDetailList = masterRouteDetails;
            }

            return new ResultById<MasterRoute>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = masterRoute
            };

        }

        public async Task<Result> UpdateAsync(MasterRoute route)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlRoute", XmlUtility.XmlSerializeToString(route), DbType.Xml);
            dynamicParameters.Add("@RouteId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            DataBaseFactory.QuerySP("Usp_MasterRoute_Update", dynamicParameters, "Update Route");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
            };
        }
    }
}
