namespace TMSWebAPI.Helper
{
    public static class TemplateUtils
    {
        public static Dictionary<string, string> GetHeaderTypeMap(IDictionary<string, object> templateRow)
        {
            var headerTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var key in templateRow.Keys)
            {
                if (key.StartsWith("H", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(key.Substring(1), out int index))
                {
                    var dKey = $"D{index}";

                    if (templateRow[key] is string header &&
                        templateRow.TryGetValue(dKey, out var typeObj) &&
                        typeObj is string dataType &&
                        !string.IsNullOrWhiteSpace(header) &&
                        !string.IsNullOrWhiteSpace(dataType))
                    {
                        headerTypeMap[header] = dataType;
                    }
                }
            }

            return headerTypeMap;
        }

        public static bool IsValidDataType(object value, string expectedType)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return true; // null or empty is allowed

            try
            {
                switch (expectedType.ToLower())
                {
                    case "int":
                    case "int32":
                    case "int64":
                        return long.TryParse(value.ToString(), out _);
                    case "decimal":
                        return decimal.TryParse(value.ToString(), out _);
                    case "datetime":
                        return DateTime.TryParse(value.ToString(), out _);
                    case "bool":
                    case "boolean":
                        return bool.TryParse(value.ToString(), out _);
                    case "string":
                        return true;
                    default:
                        return true; // treat unknown type as string
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetFriendlyTypeName(string systemType)
        {
            return systemType.ToLowerInvariant() switch
            {
                "int" => "number like 1,2,..",
                "int32" => "number like 1,2,..",
                "int64" => "number like 1,2,..",
                "decimal" => "number like 1.00,2.50,..",
                "double" => "number like 1.00,2.50,..",
                "float" => "number like 1.00,2.50,..",
                "datetime" => "date like 12-04-2025",
                "bool" => "true/false",
                "boolean" => "true/false",
                "string" => "text",
                _ => systemType // fallback to raw type name
            };
        }
    }
}
