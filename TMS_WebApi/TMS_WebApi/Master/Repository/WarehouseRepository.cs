using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace TMSWebAPI.Repository
{
    public class WarehouseRepository : BaseRepository, IWarehouseRepository
    {
        public async Task<ResultList<MasterWarehouse>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);
            // Execute Stored Procedure
            var warehouses = DataBaseFactory.QuerySP<MasterWarehouse>("Usp_MasterWarehouse_GetAll", dynamicParameters, "Warehouse Master - GetAll");
            var warehouseList = warehouses.ToList();

            // Prepare Output Result
            var result = new ResultList<MasterWarehouse>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = warehouseList
            };

            return result;
        }

        public async Task<ResultById<MasterWarehouse>> GetByIdAsync(short id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@WarehouseId", id, DbType.Int16);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            var warehouse = DataBaseFactory.QuerySP<MasterWarehouse>("Usp_MasterWarehouse_GetById", dynamicParameters, "Warehouse Master - GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterWarehouse>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = warehouse
            };

            return result;
        }

        public async Task<InsertResult> InsertAsync(MasterWarehouse objMasterWarehouse)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlWarehouse", XmlUtility.XmlSerializeToString(objMasterWarehouse), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@WarehouseId", null, DbType.Byte, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterWarehouse_Insert", dynamicParameters, "Warehouse Master - Insert");

            // Prepare Output Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte?>("@WarehouseId") ?? 0
            };

            return result;
        }

        public async Task<Result> UpdateAsync(MasterWarehouse objMasterWarehouse)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlWarehouse", XmlUtility.XmlSerializeToString(objMasterWarehouse), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@WarehouseId", null, DbType.Byte, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterWarehouse_Update", dynamicParameters, "Warehouse Master - Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
    }
}