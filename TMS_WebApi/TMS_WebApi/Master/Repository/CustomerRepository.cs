using Dapper;
using System;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class CustomerRepository: ICustomerRepository
    {


        //        public bool IsCustomerNameAvailable(string CustomerName, short CustomerId)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@CustomerId", (object)CustomerId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CustomerName", (object)CustomerName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@IsAvailable", (object)null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //            DataBaseFactory.QuerySP("Usp_MasterCustomer_IsCustomerNameAvailable", (object)dynamicParameters, "Customer Master - IsCustomerNameAvailable");
        //            return dynamicParameters.Get<bool>("@IsAvailable");
        //        }

        //        public bool IsCustomerNameExistWithGstNo(string CustomerName, string gstNo)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@GstNo", (object)gstNo, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CustomerName", (object)CustomerName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@IsAvailable", (object)null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //            DataBaseFactory.QuerySP("Usp_MasterCustomer_IsCustomerNameExistWithGstNo", (object)dynamicParameters, "Customer Master - IsCustomerNameAvailable");
        //            return dynamicParameters.Get<bool>("@IsAvailable");
        //        }

        //        public MasterCustomer IsCustomerExistByLocationPaybas(
        //  short locationId,
        //  byte paybasId,
        //  string customerCode,
        //  bool allowWalkIn)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@LocationId", (object)locationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@PaybasId", (object)paybasId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CustomerCode", (object)customerCode, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@AllowWalkIn", (object)allowWalkIn, new DbType?(DbType.Boolean), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            return DataBaseFactory.QuerySP<MasterCustomer>("Usp_Docket_IsCustomerExistByLocationPaybas", (object)dynamicParameters, "Docket - IsCustomerExistByLocationPaybas").FirstOrDefault<MasterCustomer>();
        //        }
        //        public MasterCustomer IsCustomerCodeExistForOrder(
        //string customerCode,
        //byte companyId)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@CustomerCode", (object)customerCode, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CompanyId", (object)companyId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            return DataBaseFactory.QuerySP<MasterCustomer>("Usp_MasterCustomer_IsCustomerCodeExistForOrder", (object)dynamicParameters, "Customer Master - CheckValidCustomerCode").FirstOrDefault<MasterCustomer>();
        //        }

        //        public AutoCompleteResult IsCustomerCodeExistByLocation(
        //  string customerCode,
        //  short locationId,
        //  byte companyId)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@CustomerCode", (object)customerCode, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@LocationId", (object)locationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CompanyId", (object)companyId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterCustomer_IsCustomerCodeExistByLocation", (object)dynamicParameters, "Customer Master - IsCustomerCodeExistByLocation").FirstOrDefault<AutoCompleteResult>();
        //        }


        //        public MasterCustomer IsCustomerExistByLocationPaybasWithGST(
        //  short locationId,
        //  byte paybasId,
        //  string customerCode,
        //  bool allowWalkIn)
        //        {
        //            DynamicParameters dynamicParameters = new DynamicParameters();
        //            dynamicParameters.Add("@LocationId", (object)locationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@PaybasId", (object)paybasId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@CustomerCode", (object)customerCode, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            dynamicParameters.Add("@AllowWalkIn", (object)allowWalkIn, new DbType?(DbType.Boolean), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //            return DataBaseFactory.QuerySP<MasterCustomer>("Usp_Docket_IsCustomerExistByLocationPaybasWithGST", (object)dynamicParameters, "Docket - IsCustomerExistByLocationPaybas").FirstOrDefault<MasterCustomer>();
        //        }


        public async Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteCustomerList(string customerCode, byte companyId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CustomerCode", customerCode, DbType.String);
            dynamicParameters.Add("@CompanyId", companyId, DbType.Byte);

            return await DataBaseFactory.QuerySPAsync<AutoCompleteResult>(
                "Usp_MasterCustomer_GetAutoCompleteCustomerList",
                dynamicParameters,
                "Customer Master - GetAutoCompleteCustomerList"
            );
        }
        public async Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
         int pageSize = 10,
         DateTime? startDate = null,
         DateTime? endDate = null,
         int? decryptedCompanyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@CompanyId", decryptedCompanyId, DbType.Int32);
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            var customers = DataBaseFactory.QuerySP<dynamic>("Usp_MasterCustomer_GetAll", dynamicParameters, "Customer Master - GetAll");
            var customerList = customers.ToList();

            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = customerList
            };
            return result;
        }
        public async Task<ResultById<MasterCustomer>> GetById(short id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CustomerId", id, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            try
            {
                // Use your existing QueryMultipleSP method with tuple to handle multiple result sets
                var (customerBasic, customerDetail, customerAddress, sharedEmailConfig, emailReportConfigs) = 
                    DataBaseFactory.QueryMultipleSP<MasterCustomer, MasterCustomerDetail, MasterCustomerAddressInfo, MasterCustomerSharedEmailConfig, 
                MasterCustomerEmailReportConfig>("Usp_MasterCustomer_GetById", dynamicParameters, "Customer Master - GetById");
                var customer = customerBasic?.FirstOrDefault();
                if (customer != null)
                {
                    // Populate navigation properties with data from other result sets
                    customer.MasterCustomerDetail = customerDetail?.FirstOrDefault() ?? new MasterCustomerDetail(); 
                    customer.MasterCustomerAddressInfo = customerAddress?.FirstOrDefault() ?? new MasterCustomerAddressInfo();

                    // Populate email configuration properties
                    customer.SharedEmailConfig = sharedEmailConfig?.FirstOrDefault();
                    customer.EmailReportConfigs = emailReportConfigs?.ToList() ?? new List<MasterCustomerEmailReportConfig>();

                }
                var result = new ResultById<MasterCustomer>()
                {
                    IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                    Message = dynamicParameters.Get<string>("@Message"),
                    Data = customer
                };
                return result;
            }
            catch (Exception ex)
            {
                var result = new ResultById<MasterCustomer>()
                {
                    IsSuccessfull = false,
                    Message = $"Error retrieving customer: {ex.Message}",
                    Data = null
                };
                return result;
            }
        }
      
        
        
        public async Task<InsertResult> Insert(MasterCustomer objMasterCustomer)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCustomer", XmlUtility.XmlSerializeToString(objMasterCustomer), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@CustomerId", null, DbType.Int16, ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterCustomer_Insert", dynamicParameters, "Customer Master - Insert");

            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@CustomerId")
            };
        }


        public async Task<Result> Update(MasterCustomer objMasterCustomer)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCustomer", XmlUtility.XmlSerializeToString(objMasterCustomer), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@CustomerId", (object)null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());;
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            DataBaseFactory.QuerySP("Usp_MasterCustomer_Update", dynamicParameters, "Customer Master - Update");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<bool> IsCustomerNameAvailableAsync(string customerName, short customerId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@CustomerId", customerId, DbType.Int16);
            dynamicParameters.Add("@CustomerName", customerName, DbType.String);
            dynamicParameters.Add("@IsAvailable",
                dbType: DbType.Boolean,
                direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterCustomer_IsCustomerNameAvailable",
                dynamicParameters,
                "Customer Master - IsCustomerNameAvailable");

            return dynamicParameters.Get<bool>("@IsAvailable");
        }

        public async Task<string> GetModuleRuleByIdAndRuleIdAsync(byte moduleId, short ruleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@ModuleId", moduleId, DbType.Byte);
            dynamicParameters.Add("@RuleId", ruleId, DbType.Int16);
            dynamicParameters.Add("@RuleValue", null, DbType.String, ParameterDirection.Output, 100);

             DataBaseFactory.QuerySPAsync("Usp_MasterRules_GetModuleRuleByIdAndRuleId",dynamicParameters,"CustomerContract Master - GetModuleRuleByIdAndRuleId" );
             return dynamicParameters.Get<string>("@RuleValue");
        }


        public async Task<ResultList<dynamic>> VendorList( long? user = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            // Input
            dynamicParameters.Add("@UserId", user);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterVendor_GetAggregatorList",
                dynamicParameters,
                "Usp_MasterVendor_GetAggregatorList").ToList();

            return new ResultList<dynamic>
            {
                Data = list,

            };
        }
        public async Task<ResultList<dynamic>> CustomerGrouplist( long? companyid = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            // Input
            dynamicParameters.Add("@CompanyId", companyid);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterCustomerGroup_GetDropDownCustomerList",
                dynamicParameters,
                "Usp_MasterCustomerGroup_GetDropDownCustomerList").ToList();

            return new ResultList<dynamic>
            {
                Data = list,

            };
        }


        public async Task<ResultById<dynamic>> GetByIdAsync(int customerId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CustomerId", customerId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            // Execute SP with 6 result sets
            var resultSets = DataBaseFactory.QueryMultipleSP<dynamic, dynamic, dynamic, dynamic, dynamic, dynamic>(
                "[dbo].[Usp_MasterCustomer_GetById_ViewPage]",
                dynamicParameters,
                "Customer ViewPage GetById"
            );

            // RESULT SET 1 - Basic Details
            var basicDetails = resultSets.Item1.FirstOrDefault();

            // RESULT SET 2 - Detail Info (Deal Persons)
            var detailInfo = resultSets.Item2.FirstOrDefault();

            // RESULT SET 3 - Billing Address
            var billingAddress = resultSets.Item3.FirstOrDefault();

            // RESULT SET 4 - Address Mapping (Multi-locations)
            var addressMapping = resultSets.Item4.ToList();

            // RESULT SET 5 - GST Registration
            var gstRegistrations = resultSets.Item5.ToList();

            // RESULT SET 6 - GST Plant Locations
            var gstPlantLocations = resultSets.Item6.ToList();

            // MERGE DATA
            dynamic customerData = null;

            if (basicDetails != null)
            {
                customerData = new
                {
                    BasicDetails = basicDetails,
                    DetailInfo = detailInfo,
                    BillingAddress = billingAddress,
                    AddressMapping = addressMapping,
                    GstRegistrations = gstRegistrations?.Select(gst =>
                    {
                        var gstDict = (IDictionary<string, object>)gst;
                        var gstId = gstDict.ContainsKey("GstId") ? Convert.ToInt64(gstDict["GstId"]) : 0;

                        // Attach plant locations to respective GST
                        var plantLocs = gstPlantLocations?
                            .Where(pl =>
                            {
                                var plDict = (IDictionary<string, object>)pl;
                                return plDict.ContainsKey("GstId") &&
                                       Convert.ToInt64(plDict["GstId"]) == gstId;
                            })
                            .ToList() ?? new List<dynamic>();

                        gstDict["PlantLocations"] = plantLocs;
                        return gst;
                    }).ToList()
                };
            }

            return new ResultById<dynamic>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = customerData
            };
        }





    }
}
