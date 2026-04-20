

using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IExcelImportRepository
    {


        IEnumerable<dynamic> GetTemplateHeaders(string templateName);

        Task<ExcelUploadModelResponse<dynamic>> BulkInsertGeneric(string xmlParameter, string procedureName, string xmlData, long userId);




    }
}
