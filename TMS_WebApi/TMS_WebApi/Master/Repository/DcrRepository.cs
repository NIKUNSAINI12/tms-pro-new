using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class DcrRepository : BaseRepository, IDcrRepository
    {
      
        public async Task<InsertResult> DumtcoDcrInsertAsync(List<MasterDcr> objMasterDcr)
        {
            List<MasterDcr> masterDcrList = new List<MasterDcr>();
            foreach (MasterDcr masterDcr1 in objMasterDcr)
            {
                string str = masterDcr1.SeriesFrom;
                string KeyCode1 = masterDcr1.SeriesFrom;
                string KeyCode2 = ".";
                string[,] strArray = new string[(masterDcr1.Total / (Decimal)masterDcr1.PageSize).ConvertToInt(), 2];
                int index1 = 0;
                for (int index2 = 2; (Decimal)index2 <= masterDcr1.Total; ++index2)
                {
                    KeyCode1 = StringFunctions.NextKeyCode(KeyCode1);

                    if (index2 % masterDcr1.PageSize == 0)
                    {
                        strArray[index1, 0] = str;
                        strArray[index1, 1] = KeyCode1;
                        str = StringFunctions.NextKeyCode(KeyCode1);
                        ++index1;
                    }
                }
                for (int index2 = 0; index2 <= strArray.GetUpperBound(0); ++index2)
                {
                    if (index2 == 1)
                        KeyCode2 = "Z";
                    if (index2 > 0)
                        KeyCode2 = StringFunctions.NextKeyCode(KeyCode2);
                    if (masterDcr1.Total == new Decimal(1))
                    {
                        strArray[index1, 0] = str;
                        strArray[index1, 1] = KeyCode1;
                    }
                    MasterDcr masterDcr2 = new MasterDcr();
                    masterDcr2.DocumentTypeId = masterDcr1.DocumentTypeId;
                    masterDcr2.BookCode = masterDcr1.BookCode;
                    masterDcr2.SeriesFrom = strArray[index2, 0];
                    masterDcr2.SeriesTo = strArray[index2, 1];
                    masterDcr2.LocationId = masterDcr1.LocationId;
                    masterDcr2.Total = (Decimal)masterDcr1.PageSize;
                    masterDcr2.BusinessTypeId = masterDcr1.BusinessTypeId;
                    masterDcr2.IsActive = true;
                    masterDcr2.Suffix = KeyCode2;
                    masterDcr2.SuffixBase = ".";
                    masterDcr2.EntryBy = masterDcr1.EntryBy;
                    masterDcr2.EntryDate = DateTime.Now;
                    masterDcr2.CompanyId = masterDcr1.CompanyId;
                    MasterDcr masterDcr3 = masterDcr2;
                    masterDcrList.Add(masterDcr3);
                }
            }
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlDcr", (object)XmlUtility.XmlSerializeToString((object)masterDcrList), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            // Execute Stored Procedure
            var dcrResults = DataBaseFactory.QuerySP<MasterDcr>("Usp_MasterDcrDumtco_Insert", dynamicParameters, "Dcr Master - Insert");

            // Prepare Output Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = 0 // Since we removed Id output parameter
            };
            return result;
        }


        public async Task<ResultById<MasterDcr>> GetDetailByDocumentTypeIdAndDocumentNumber(byte documentTypeId,string seriesFrom)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DocumentTypeId", (object)documentTypeId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SeriesFrom", (object)seriesFrom, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());


            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            var receiver = DataBaseFactory.QuerySP<MasterDcr>("Usp_MasterDcr_GetDetailByDocumentTypeIdAndDocumentNumber", dynamicParameters, "Receiver Master - GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterDcr>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = receiver
            };

            return result;
        }


        public async Task<InsertResult> SplitAsync(MasterDcr objMasterDcr)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameter
            dynamicParameters.Add("@XmlDcr", XmlUtility.XmlSerializeToString(objMasterDcr), DbType.Xml);

            // Output parameters
            dynamicParameters.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
          //  dynamicParameters.Add("@Id", dbType: DbType.Int64, direction: ParameterDirection.Output); // new Id from SP

            // Execute SP
            await DataBaseFactory.QuerySPAsync("Usp_MasterDcr_Split", dynamicParameters, "DCR Master - Split");

            // Prepare output
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
               // Id = dynamicParameters.Get<long?>("@Id")
            };

            return result;
        }




        public async Task<InsertResult> ReallocateAsync(MasterDcr objMasterDcr)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameter
            dynamicParameters.Add("@XmlDcr", XmlUtility.XmlSerializeToString(objMasterDcr), DbType.Xml);

            // Output parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // Execute Stored Procedure
            await DataBaseFactory.QuerySPAsync("Usp_MasterDcr_Reallocate", dynamicParameters, "DCR Master - Reallocate");

            // Prepare Output
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }


        public async Task<ResultById<List<DcrManagementHistory>>> GetManagementHistoryByDocumentTypeIdAndDocumentNumber(
            byte documentTypeId,
            string seriesFrom)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DocumentTypeId", documentTypeId, DbType.Byte);
            dynamicParameters.Add("@SeriesFrom", seriesFrom, DbType.String);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            // Execute Stored Procedure (saari rows lene ke liye)
            var dcrList = DataBaseFactory.QuerySP<DcrManagementHistory>(
                "Usp_MasterDcr_GetManagementHistoryByDocumentTypeIdAndDocumentNumber",
                dynamicParameters,
                "Receiver Master - GetById").ToList();

            // Prepare Output Result
            var result = new ResultById<List<DcrManagementHistory>>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = dcrList
            };

            return result;
        }




    }
}

