

namespace TMSWebAPI.Models
{
    public class ExcelUploadModelResponse<T> : UploadResultCount
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<T> ResultList { get; set; }
    }

    public class UploadResultCount
    {
        public int TotalUploaded { get; set; }
        public int SuccessfullyInserted { get; set; }
        public int FailedRecords { get; set; }

    }

    //public class UploadResultBase
    //{
    //    public int RowNumber { get; set; }
    //    public bool IsUploaded { get; set; }
    //    public string UploadStatus { get; set; }
    //}
}
