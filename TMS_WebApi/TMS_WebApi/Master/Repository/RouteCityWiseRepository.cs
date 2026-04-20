// =============================================================================
using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class RouteCityWiseRepository : IRouteCityWiseRepository
    {
        public async Task<InsertResult> InsertAsync(MasterRouteCityWise routeMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Determine which stored procedure to call based on RouteId
            string storedProcedure = routeMaster.RouteId == 0 ?
                "Usp_MasterRouteCityWise_Insert" :
                "Usp_MasterRouteCityWise_Update";

            dynamicParameters.Add("@XmlRoute", (object)XmlUtility.XmlSerializeToString((object)routeMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            // For Insert procedure, use @DocumentId; for Update, use @RouteId
            if (routeMaster.RouteId == 0)
            {
                dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            }
            else
            {
                dynamicParameters.Add("@RouteId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            }

            DataBaseFactory.QuerySP(storedProcedure, dynamicParameters, routeMaster.RouteId == 0 ? "Insert Route master" : "Update Route master");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = routeMaster.RouteId == 0 ?
                    dynamicParameters.Get<int>("@DocumentId") :
                    dynamicParameters.Get<short>("@RouteId"),
            };

            return result;
        }


        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var routeMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterRouteCityWise_GetAll]", dynamicParameters, "RouteMasterList _GetAll");
            var routeMasterList = routeMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = routeMasterList
            };

            return result;
        }

        
        public async Task<ResultById<MasterRouteCityWise>> GetByIdAsync(short RouteId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@RouteId", RouteId, DbType.Int16, ParameterDirection.Input);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 500);

            // Execute Stored Procedure with multiple result sets
            var tuple = DataBaseFactory.QueryMultipleSP<MasterRouteCityWise, MasterRouteCityWiseDetail>(
                "[Usp_MasterRouteCityWise_GetDetailById]",
                dynamicParameters,
                "RouteMaster_GetById"
            );

            MasterRouteCityWise masterRouteCityWise = new MasterRouteCityWise();

            if (tuple != null)
            {
                masterRouteCityWise = tuple.Item1.FirstOrDefault() ?? new MasterRouteCityWise();
                masterRouteCityWise.RouteDetailList = tuple.Item2?.ToList() ?? new List<MasterRouteCityWiseDetail>();
            }

            // Prepare Output Result
            var result = new ResultById<MasterRouteCityWise>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = masterRouteCityWise
            };

            return result;
        }



        /// <summary>
        /// Raj Code Satart from here
        /// </summary>
        /// <param name="routeId"></param>
        /// <param name="vehicleTypeId"></param>
        /// <returns></returns>



        // Get By Id (Standard Route Charge View)
        public async Task<ResultById<MasterStandardRouteCharge>> StandardRouteChargeView(short routeId, int vehicleTypeId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@RouteId", routeId, DbType.Int16);
            dynamicParameters.Add("@VehicleTypeId", vehicleTypeId, DbType.Int32);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 500);
            Tuple<IEnumerable<MasterStandardRouteCharge>, IEnumerable<MasterStandardRouteChargeExpense>> tuple = DataBaseFactory.QueryMultipleSP<MasterStandardRouteCharge, MasterStandardRouteChargeExpense>("Usp_MasterStandardRouteCharge_View_New", (object)dynamicParameters, "Docket");
            MasterStandardRouteCharge RouteCharge = tuple.Item1.FirstOrDefault<MasterStandardRouteCharge>();
            RouteCharge.ChargeList = tuple.Item2.ToList<MasterStandardRouteChargeExpense>();
            

            // Prepare Result
            var result = new ResultById<MasterStandardRouteCharge>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = RouteCharge
            };

            return result;
        }

        // StandardRouteChargeUpdate
        public async Task<InsertResult> StandardRouteChargeUpdate(MasterStandardRouteCharge objStandardRouteCharge)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@Xml", XmlUtility.XmlSerializeToString(objStandardRouteCharge), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 500);

            // Execute Stored Procedure
            await DataBaseFactory.QuerySPAsync(
                "Usp_MasterStandardRouteCharge_Update",
                dynamicParameters,
                "Standard Route Charge - Update"
            );

            // Prepare Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }

        //Raj code end here 




    }
}
