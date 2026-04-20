namespace TMSWebAPI.Models
{
  public class AutoCompleteResult
  {
    public AutoCompleteResult()
    {
      this.Name = string.Empty;
      this.Value = string.Empty;
    }

    public string Name { get; set; }

    public string Value { get; set; }

    public string Description { get; set; }
     
        public bool IsActive { get; set; }
  }
}
