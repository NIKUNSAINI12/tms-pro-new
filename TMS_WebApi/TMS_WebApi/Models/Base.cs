using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 


namespace TMSWebAPI.Models
{
  public class Base
  {
    public Base()
    {
      //this.EntryBy = 1;
      //this.UpdateBy = 1;
      //this.CompanyId = 1;
    }

        public byte? CompanyId { get; set; }
        public bool IsActive { get; set; }
    
    public string? Active { get; set; }

    [JsonIgnore]
    public string? EntryBy { get; set; }

    
    public DateTime? EntryDate { get; set; }


     [JsonIgnore]
     public string? UpdateBy { get; set; }

 
    public DateTime? UpdateDate { get; set; }

 
  }
}
