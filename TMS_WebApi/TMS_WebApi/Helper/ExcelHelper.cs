using ClosedXML.Excel;
using TMSWebAPI.Repository;
using System.Xml.Linq;

namespace TMSWebAPI.Helper
{
    public static class ExcelHelper
    {

        public static List<Dictionary<string, string>> ReadExcelDynamic(IFormFile file, IEnumerable<dynamic> templateData)
        {
            {
                var result = new List<Dictionary<string, string>>();

                // STEP 1: Fetch expected headers from DB
                var expectedHeaders = new List<string>();

                var firstRow = templateData.FirstOrDefault();

                if (firstRow == null)
                    throw new Exception("Template not found for the given name.");

                var rowDict = (IDictionary<string, object>)firstRow;

                foreach (var kvp in rowDict)
                {
                    if (kvp.Key.StartsWith("H", StringComparison.OrdinalIgnoreCase) &&
                        !string.IsNullOrWhiteSpace(kvp.Value?.ToString()))
                    {
                        expectedHeaders.Add(kvp.Value.ToString().Trim());
                    }
                }

                // STEP 2: Open Excel file and read actual headers
                using (var stream = file.OpenReadStream())
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var actualHeaders = worksheet.Row(1).Cells().Select(c => c.GetString().Trim()).ToList();

                    // STEP 3: Validate headers
                    var missingHeaders = expectedHeaders.Except(actualHeaders, StringComparer.OrdinalIgnoreCase).ToList();
                    if (missingHeaders.Any())
                    {
                        throw new Exception($"Missing or invalid columns: {string.Join(", ", missingHeaders)}. Please use the correct template.");
                    }

                    // STEP 4: Read and return data
                    foreach (var row in worksheet.RowsUsed().Skip(1))
                    {
                        var rowData = new Dictionary<string, string>();

                        for (int i = 0; i < actualHeaders.Count; i++)
                        {
                            var cellValue = row.Cell(i + 1).GetValue<string>()?.Trim();
                            rowData[actualHeaders[i]] = cellValue;
                        }

                        result.Add(rowData);
                    }
                }

                return result;
            }

        }
        //public static List<Dictionary<string, string>> ReadExcelDynamic(IFormFile file)
        //{
        //    var result = new List<Dictionary<string, string>>();

        //    using (var stream = file.OpenReadStream())
        //    using (var workbook = new XLWorkbook(stream))
        //    {
        //        var worksheet = workbook.Worksheet(1);
        //        var headers = worksheet.Row(1).Cells().Select(c => c.GetString().Trim()).ToList();

        //        foreach (var row in worksheet.RowsUsed().Skip(1))
        //        {
        //            var rowDict = new Dictionary<string, string>();

        //            for (int i = 0; i < headers.Count; i++)
        //            {
        //                var cellValue = row.Cell(i + 1).GetValue<string>()?.Trim();
        //                rowDict[headers[i]] = cellValue;
        //            }

        //            result.Add(rowDict);
        //        }
        //    }

        //    return result;
        //}

        public static List<T> ReadExcel<T>(IFormFile file) where T : new()
        {
            var result = new List<T>();

            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            var headerCells = worksheet.Row(1).Cells();
            var actualHeaders = headerCells.Select(c => c.GetValue<string>()?.Trim()).ToList();

            var expectedHeaders = typeof(T).GetProperties()
                .Select(p => p.Name)
                .ToList();

            var missingHeaders = expectedHeaders.Except(actualHeaders, StringComparer.OrdinalIgnoreCase).ToList();
            if (missingHeaders.Any())
            {
                throw new Exception($"Invalid or missing columns: {string.Join(", ", missingHeaders)}. Please use the correct template.");
            }

            var headerDict = headerCells.ToDictionary(c => c.Address.ColumnNumber, c => c.GetValue<string>());

            for (int row = 2; row <= worksheet.LastRowUsed().RowNumber(); row++)
            {
                var obj = new T();
                foreach (var prop in typeof(T).GetProperties())
                {
                    var column = headerDict.FirstOrDefault(h =>
                        h.Value.Equals(prop.Name, StringComparison.OrdinalIgnoreCase)).Key;

                    if (column == 0) continue;

                    var cellValue = worksheet.Cell(row, column).GetValue<string>();
                    prop.SetValue(obj, Convert.ChangeType(cellValue, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType));
                }
                result.Add(obj);
            }

            return result;
        }


        public static byte[] GenerateTemplate<T>() where T : class, new()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Template");

            var properties = typeof(T).GetProperties();

            // Write column headers
            int col = 1;
            foreach (var prop in properties)
            {
                worksheet.Cell(1, col).Value = prop.Name;
                worksheet.Cell(1, col).Style.Font.Bold = true;
                worksheet.Cell(1, col).Style.Fill.BackgroundColor = XLColor.LightGray;
                worksheet.Column(col).Width = 20;
                col++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public static string ConvertToXml(List<Dictionary<string, string>> data, string rootName = "Items", string itemName = "Item")
        {
            XElement root = new XElement(rootName);

            foreach (var row in data)
            {
                XElement item = new XElement(itemName);
                foreach (var kvp in row)
                {
                    item.Add(new XElement(kvp.Key, kvp.Value ?? string.Empty));
                }
                root.Add(item);
            }

            return root.ToString();
        }





    }
}
