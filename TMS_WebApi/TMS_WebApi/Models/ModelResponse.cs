namespace TMSWebAPI.Models

{
    public class ModelResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string? DocumentId { get; set; }
        public string? DocumentNo { get; set; }
        public object? Data { get; set; }
        public int TotalCount { get; set; }
        public int StatusCode { get; set; }
    }

    public class ModelResponseForLogin
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string? DocumentId { get; set; }
        public string? DocumentNo { get; set; }
        public string? OTP { get; set; }
        public string? LoginId { get; set; }

        public object? Data { get; set; }
        public int TotalCount { get; set; }
        public int StatusCode { get; set; }
    }





}
