using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

[XmlRoot("DrsClose")]
public class DrsCloseRequestDto
{
    public long DrsId { get; set; }
    [XmlArray("DocketDetails")]
    [XmlArrayItem("DrsDocket")]
    public List<DrsCloseDocketDto> DocketDetails { get; set; }
}

public class DrsCloseDocketDto
{
    public long DocketId { get; set; }
    [XmlElement("DeliverPart")]
    public List<DeliveredPartItem> PartDeliveries { get; set; }
}

public class DeliveredPartItem
{
    public long InvoiceId { get; set; }
    public decimal CollectedAmount { get; set; }
}

class Program
{
    static void Main()
    {
        var req = new DrsCloseRequestDto
        {
            DrsId = 1,
            DocketDetails = new List<DrsCloseDocketDto>
            {
                new DrsCloseDocketDto
                {
                    DocketId = 123,
                    PartDeliveries = new List<DeliveredPartItem>
                    {
                        new DeliveredPartItem { InvoiceId = 10, CollectedAmount = 50 },
                        new DeliveredPartItem { InvoiceId = 11, CollectedAmount = 60 }
                    }
                }
            }
        };

        var serializer = new XmlSerializer(typeof(DrsCloseRequestDto));
        using (var sw = new StringWriter())
        {
            serializer.Serialize(sw, req);
            Console.WriteLine(sw.ToString());
        }
    }
}
