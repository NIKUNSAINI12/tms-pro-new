using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class General { }
    public class MasterGeneral : BaseModel
    {
        [Required(ErrorMessage = "Please select Code Type")]
        [Display(Name = "Code Type")]
        public string CodeTypeId { get; set; }
        //public short CodeTypeId { get; set; }

        public string? CodeId { get; set; }
       
        //public short? CodeId { get; set; }

        //[Remote("IsGeneralNameAvailable", "General", AdditionalFields = "CodeTypeId,CodeId,_CodeIdToken", ErrorMessage = "Already exists.", HttpMethod = "POST")]
        [Display(Name = "Code Description")]
        [StringLength(50, ErrorMessage = "Code Description must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string CodeDescription { get; set; }

        [Display(Name = "Code Type")]
        public string? CodeType { get; set; }
        //public short? UpdateBy { get; set; }




        [Display(Name = "Used In")]
        public string? UsedIn { get; set; }
    }
    public class CodeTypeByName
    {
        public string CodeTypeId { get; set; }
        //public short CodeTypeId { get; set; }

        public string CodeId { get; set; }
        //public byte CodeId { get; set; }
        public string CodeDescription { get; set; }
    }

    public class NameValue
    {
        public string Name { get; set; }
        public string Value { get; set; }

    }

    public class Result
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public bool IsAvailable { get; set; }
    }


    public class Result<T>
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

    }

   

    public class InsertResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public string GroupCode { get; set; }
        public long? Id { get; set; }
        public long documentId { get; set; }     // ✅ MUST MATCH SP
        public string documentNo { get; set; }   // ✅ OPTIONAL
    }


    public class ResultById<T>
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }

        public T Data { get; set; }
    }

    public class ResultList<T>
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }

        public List<T> List { get; set; }

        public Object Data { get; set; }

        public int TotalCount { get; set; }
    }





}
