using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterSetup : BaseModel
    {
        public string SeriesLength { get; set; }

    }
    public class MasterDcr : BaseModel
    {
        
        public long Id { get; set; }

        [Display(Name = "Document Type")]
        [Required(ErrorMessage = "Please select Document Type")]
        public byte DocumentTypeId { get; set; }

        [Display(Name = "Document Type")]
        public string DocumentTypeName { get; set; }

        [Display(Name = "Book Code")]
        [Required(ErrorMessage = "Enter Book Code")]
        public string BookCode { get; set; }

        [Display(Name = "Business Type")]
        public byte BusinessTypeId { get; set; }

        [Required(ErrorMessage = "Enter Series From")]
        [Display(Name = "Series From")]
        public string SeriesFrom { get; set; }

        
        public string SeriesTo { get; set; }

        
        [Required(ErrorMessage = "Please select Location")]
        public short LocationId { get; set; }

        
        public string AllotedCategory { get; set; }

        public string AllotedCategoryName { get; set; }

       
        public short? AllotedTo { get; set; }

       
        public string SuffixBase { get; set; }

      
       
        public string DocumentNumber { get; set; }

        
        [Required(ErrorMessage = "Enter Page Size")]
        public int PageSize { get; set; }

    
        public Decimal Total { get; set; }

        public string SeriesFromBase { get; set; }

        public string SeriesToBase { get; set; }

      //  [RequiredIf("AllotedCategory != ''", ErrorMessage = "Please enter Alloted Name")]
        public string AllotedToName { get; set; }

        public DateTime AllotedDate { get; set; }

        public short? AllotedToOld { get; set; }

        public string AllotedToNameOld { get; set; }

        public string Suffix { get; set; }

        [Display(Name = "Location")]
        public string LocationCode { get; set; }

        public short LocationIdOld { get; set; }

        public string LocationCodeOld { get; set; }

        public string AllotedCategoryOld { get; set; }

        public string BusinessType { get; set; }

        public string ActionName { get; set; }

        public string ActionId { get; set; }

        public Decimal Used { get; set; }

        public Decimal Cancelled { get; set; }

        public Decimal Void { get; set; }

        public bool IsBusinessTypeWise { get; set; }

        public string SeriesLength { get; set; }
        //
    }
}
