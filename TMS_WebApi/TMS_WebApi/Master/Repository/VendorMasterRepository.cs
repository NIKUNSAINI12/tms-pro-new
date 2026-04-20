//namespace TMSWebAPI.Master.Repository
//{
//    public class VendorMasterRepository
//    {
//    }
//}


using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using static Dapper.SqlMapper;

namespace TMSWebAPI.Master.Repository
{
    public class VendorMasterRepository : IVendorRepository
    {
        public async Task<InsertResult> CreateVendorAsync(VendorMaster vendor)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();




            dynamicParameters.Add("@XmlVendor", (object)XmlUtility.XmlSerializeToString((object)vendor), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@VendorId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterVendor_Insert", dynamicParameters, "Insert Address master");



            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@VendorId")
            };
        }

        public async Task<ResultList<dynamic>> GetAllVendorAsync(string? SearchText, int pageNumber = 1,
         int pageSize = 10,
         DateTime? startDate = null,
         DateTime? endDate = null,
         long? companyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();



            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@LoginCompanyId", (object)companyId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", (object)startDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@EndDate", (object)endDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());




            var vendorList = DataBaseFactory.QuerySP<dynamic>("Usp_MasterVendor_GetAll", dynamicParameters, "Vendor_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = vendorList
            };
        }



        public async Task<ResultById<VendorMaster>> GetVendorByIdAsync(string vendorId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@VendorId", Convert.ToInt16(vendorId), DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            try
            {
                // Match SP resultset order exactly
                var (vendorBasic,
                     vendorDetail,
                     sharedEmailConfig,
                     emailReportConfigs) =

                DataBaseFactory.QueryMultipleSP<
                    VendorMaster,
                    VendorDetailMst,
                    MasterVendorSharedEmailConfig,
                    MasterVendorEmailReportConfig>
                (
                    "Usp_MasterVendor_GetById",
                    dynamicParameters,
                    "Vendor Master - GetById"
                );

                var vendor = vendorBasic?.FirstOrDefault();

                if (vendor != null)
                {
                    // Vendor Detail
                    vendor.MasterVendorDetail =
                        vendorDetail?.FirstOrDefault() ?? new VendorDetailMst();

                    //// PayBas Mapping
                    //vendor.PayBas =
                    //    payBas?.ToArray() ?? Array.Empty<MasterGeneral>();

                    // Shared Email Config
                    vendor.SharedEmailConfig =
                        sharedEmailConfig?.FirstOrDefault();

                    // Email Report Config List
                    vendor.EmailReportConfigs =
                        emailReportConfigs?.ToList() ?? new List<MasterVendorEmailReportConfig>();
                }

                var result = new ResultById<VendorMaster>()
                {
                    IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                    Message = dynamicParameters.Get<string>("@Message"),
                    Data = vendor
                };

                return result;
            }
            catch (Exception ex)
            {
                return new ResultById<VendorMaster>()
                {
                    IsSuccessfull = false,
                    Message = $"Error retrieving vendor: {ex.Message}",
                    Data = null
                };
            }
        }



        public async Task<Result> UpdateVendorAsync(VendorMaster vendor)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlVendor", (object)XmlUtility.XmlSerializeToString((object)vendor), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@VendorId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterVendor_Update", dynamicParameters, "Vendor_Update");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }



    }
}
