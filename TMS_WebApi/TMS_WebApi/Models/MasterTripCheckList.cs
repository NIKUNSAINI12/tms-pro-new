//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class MasterTripCheckList : BaseModel
//    {
//        public MasterTripCheckList()
//        {
//            this.DocumentList = new List<MasterTripCheckListDocument>();
//            this.SavedDocuments = "";
//            this.Documents = "";
//        }

//        public byte CheckListId { get; set; }
//        public string Description { get; set; }
//        public string Documents { get; set; }
//        public string SavedDocuments { get; set; }
//        public string Category { get; set; }
//        public byte CategoryId { get; set; }
//        public List<MasterTripCheckListDocument> DocumentList { get; set; }
//    }

//    public class MasterTripCheckListDocument
//    {
//        public byte CheckListId { get; set; }
//        public byte DocumentId { get; set; }
//        public string DocumentName { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterTripCheckList : BaseModel
    {
        public MasterTripCheckList()
        {
            this.DocumentList = new List<MasterTripCheckListDocument>();
            this.SavedDocuments = "";
            this.Documents = "";
        }

        [Required(ErrorMessage = "Please enter CheckList Id")]
        public byte CheckListId { get; set; }

        [Required(ErrorMessage = "Please enter Description")]
        [StringLength(50, ErrorMessage = "Description must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string Description { get; set; }

        public string? Documents { get; set; }
        public string? SavedDocuments { get; set; }
        public string? Category { get; set; }

        [Required(ErrorMessage = "Please enter Category Id")]
        public byte CategoryId { get; set; }

        public List<MasterTripCheckListDocument>? DocumentList { get; set; }
    }

    public class MasterTripCheckListDocument
    {
        [Required(ErrorMessage = "Please enter CheckList Id")]
        public byte CheckListId { get; set; }

        [Required(ErrorMessage = "Please enter Document Id")]
        public byte DocumentId { get; set; }
        public string? DocumentName { get; set; }
    }
}
