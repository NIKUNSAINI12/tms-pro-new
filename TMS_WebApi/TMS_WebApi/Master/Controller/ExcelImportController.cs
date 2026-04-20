using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ExcelImportController : ControllerBase
    {
        private readonly IExcelImportRepository excelImportRepository;
        private readonly FileService fileService;

        public ExcelImportController(IExcelImportRepository _excelImportRepository, FileService _fileService)
        {
            this.excelImportRepository = _excelImportRepository;
            fileService = _fileService;

        }



        //Controller

        [Authorize]
        [HttpGet("download-template/{templateName}")]
        public IActionResult DownloadTemplate(string templateName)
        {
            var results = excelImportRepository.GetTemplateHeaders(templateName);

            var firstRow = results.FirstOrDefault();
            if (firstRow == null)
            {
                ModelResponse modelResponse = new ModelResponse();
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "Template not found";
                return Ok(modelResponse);
            }



            var headers = new List<string>();

            // Read the dynamic object as a dictionary
            var rowDict = (IDictionary<string, object>)firstRow;

            foreach (var kvp in rowDict)
            {
                if (kvp.Key.StartsWith("H", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(kvp.Value?.ToString()))
                {
                    headers.Add(kvp.Value.ToString());
                }
            }

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Template");

            for (int i = 0; i < headers.Count; i++)
            {
                //worksheet.Cell(1, i + 1).Value = headers[i];
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                // Format the header cell
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.AliceBlue;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{templateName}_template.xlsx");
        }


        [HttpPost("upload-excel/{templateName}")]
        [Authorize]
        public async Task<IActionResult> UploadExcel(string templateName, IFormFile file)
        {
            var modelResponse = new ModelResponse();

            try
            {
                if (file == null || file.Length == 0)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "File is required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Allowed Excel MIME types and extensions
                var allowedContentTypes = new[] {
    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // .xlsx
    "application/vnd.ms-excel" // .xls (legacy)
};

                var allowedExtensions = new[] { ".xlsx", ".xls" };
                var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();

                if (!allowedContentTypes.Contains(file.ContentType) || !allowedExtensions.Contains(fileExtension))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid file type. Please upload a valid Excel file (.xls or .xlsx).";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                var userId = (long)HttpContext.Items["DecryptedUserId"]!;

                var templateData = excelImportRepository.GetTemplateHeaders(templateName);
                var firstRow = (IDictionary<string, object>)templateData.FirstOrDefault();

                if (firstRow == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Template not found.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                if (!firstRow.TryGetValue("UploadProcedureName", out var procObj) || procObj == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Upload procedure not configured for this template.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                if (!firstRow.TryGetValue("XmlParameterName", out var xmlpObj) || xmlpObj == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Upload XML not configured for this template.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }
                
                string uploadProcedure = procObj.ToString();
                string uploadXmlParameter = xmlpObj.ToString();
                var data = ExcelHelper.ReadExcelDynamic(file, templateData);

                if (data.Count == 0)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "No data row found. Please upload at least one data row.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Validate data types before passing to DB
                var validRows = new List<ExpandoObject>();
                var invalidRows = new List<dynamic>();

                var headerTypeMap = TemplateUtils.GetHeaderTypeMap(firstRow);



                foreach (Dictionary<string, string> row in data)
                {
                    bool isValid = true;
                    var rowStatus = new ExpandoObject() as IDictionary<string, object>;
                    foreach (var key in row.Keys)
                    {
                        string cellValue = row[key];
                        rowStatus[key] = cellValue;

                        if (headerTypeMap.TryGetValue(key, out string expectedType))
                        {
                            if (!TemplateUtils.IsValidDataType(cellValue, expectedType))
                            {
                                isValid = false;
                                string friendlyType = TemplateUtils.GetFriendlyTypeName(expectedType);
                                rowStatus["UploadStatus"] = $"Invalid data type for column '{key}'. Expected: {friendlyType}.";
                            }
                        }
                    }

                    if (isValid)
                    {
                        var expandoRow = new ExpandoObject() as IDictionary<string, object>;
                        foreach (var kvp in row)
                            expandoRow[kvp.Key] = kvp.Value;

                        validRows.Add((ExpandoObject)expandoRow);
                    }
                    else
                    {
                        invalidRows.Add(rowStatus);
                    }


                }

                // Proceed only with valid rows
                if (validRows.Count == 0)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "All rows contain invalid data.";
                    modelResponse.Data = invalidRows;
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Convert valid rows to XML
                var xmlData = XmlUtility.ConvertToXml(validRows, "Items", "Item");

                // Call procedure with valid rows only
                var result = await excelImportRepository.BulkInsertGeneric(uploadXmlParameter,uploadProcedure, xmlData, userId);

                int rowNumber = 1;

                foreach (var row in invalidRows)
                {
                    ((IDictionary<string, object>)row)["SrNo"] = rowNumber++;
                }


                // Add Sr.No. to DB result list
                foreach (dynamic item in result.ResultList)
                {
                    ((IDictionary<string, object>)item)["SrNo"] = rowNumber++;
                }

                // Merge results: DB results + pre-filtered invalids
                var fullResult = new List<dynamic>();

                // Add invalid rows (from validation) to the result list
                fullResult.AddRange(invalidRows);

                // Add valid rows (from DB) to the result list
                fullResult.AddRange(result.ResultList);



                result.ResultList = fullResult;
                result.FailedRecords += invalidRows.Count;
                result.TotalUploaded += invalidRows.Count;

                modelResponse.Data = result;
                modelResponse.IsSuccess = result.IsSuccess;
                modelResponse.Message = result.Message;
                modelResponse.StatusCode = result.IsSuccess ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;

                return Ok(modelResponse);
            }
        }












    }
}
