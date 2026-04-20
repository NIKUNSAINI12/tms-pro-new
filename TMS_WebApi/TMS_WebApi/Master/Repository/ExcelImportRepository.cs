using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using ClosedXML.Excel;
using System.Linq;
using System.Data.Common;

namespace TMSWebAPI.Master.Repository
{
    public class ExcelImportRepository:IExcelImportRepository
    {





        public IEnumerable<dynamic> GetTemplateHeaders(string templateName)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TemplateName", templateName);

            string storedProcedure = "Usp_GetTemplateHeaders";
            return DataBaseFactory.QuerySP<dynamic>(storedProcedure, parameters, "Get Template Headers");
        }

        public async Task<ExcelUploadModelResponse<dynamic>> BulkInsertGeneric(string xmlParameter, string procedureName, string xmlData, long userId)
        {
            var p = new DynamicParameters();

            p.Add(xmlParameter, xmlData, DbType.Xml);
            p.Add("@EntryBy", userId);
            p.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            p.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            //var tuple = DataBaseFactory.QueryMultipleSP<dynamic, UploadResultCount>(procedureName,p,"Generic Upload - " + procedureName
            //);

            //var resultList = tuple?.Item1?.ToList() ?? new List<dynamic>();
            //var counts = tuple?.Item2?.FirstOrDefault();

            //return new ExcelUploadModelResponse<dynamic>
            //{
            //    IsSuccess = p.Get<bool>("@IsSuccessfull"),
            //    Message = p.Get<string>("@Message"),
            //    ResultList = resultList,
            //    TotalUploaded = counts?.TotalUploaded ?? 0,
            //    SuccessfullyInserted = counts?.SuccessfullyInserted ?? 0,
            //    FailedRecords = counts?.FailedRecords ?? 0,
            //};





            var resultList = (await DataBaseFactory.QuerySPAsync<dynamic>(procedureName, p)).ToList();

            // calculate summary in backend
            var summary = new
            {
                TotalUploaded = resultList.Count,
                SuccessfullyInserted = resultList.Count(r => r.UploadStatus == "Uploaded"),
                FailedRecords = resultList.Count(r => r.UploadStatus != "Uploaded")
            };

            return new ExcelUploadModelResponse<dynamic>
            {
                IsSuccess = p.Get<bool>("@IsSuccessfull"),
                Message = p.Get<string>("@Message"),
                ResultList = resultList,
                TotalUploaded = summary.TotalUploaded,
                SuccessfullyInserted = summary.SuccessfullyInserted,
                FailedRecords = summary.FailedRecords
            };


        }







    }
}
