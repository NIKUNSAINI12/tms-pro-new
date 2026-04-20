using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System.IO;

namespace TMSWebAPI.Helper
{
    public class PdfGenerator
    {
        public static string GenerateDocketPdf(dynamic docketInfo, string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string docketNo = GetVal(docketInfo, "DocketNo");
                if (string.IsNullOrEmpty(docketNo) || docketNo == "N/A") {
                    docketNo = GetVal(docketInfo, "DocumentNo"); // Fallback
                }
                
                string fileName = $"{docketNo}.pdf";
                string filePath = Path.Combine(folderPath, fileName);

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 25, 25, 30, 30);
                    PdfWriter writer = PdfWriter.GetInstance(document, fs);
                    document.Open();

                    // Font selection
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                    Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                    Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                    // Title
                    Paragraph title = new Paragraph("DOCKET DETAILS", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    document.Add(title);
                    document.Add(new Chunk(new LineSeparator()));
                    document.Add(new Paragraph("\n"));

                    // Table for general info
                    PdfPTable mainTable = new PdfPTable(2);
                    mainTable.WidthPercentage = 100;
                    mainTable.SetWidths(new float[] { 1, 1 });

                    AddCell(mainTable, "Docket No:", docketNo, headerFont, normalFont);
                    AddCell(mainTable, "Date:", GetVal(docketInfo, "DocketDateTime"), headerFont, normalFont);
                    AddCell(mainTable, "Origin:", GetVal(docketInfo, "Origin"), headerFont, normalFont);
                    AddCell(mainTable, "Destination:", GetVal(docketInfo, "Destination"), headerFont, normalFont);
                    AddCell(mainTable, "Total Pkts:", GetVal(docketInfo, "TotalPackages"), headerFont, normalFont);
                    AddCell(mainTable, "Actual Weight:", GetVal(docketInfo, "TotalActualWeight"), headerFont, normalFont);
                    
                    document.Add(mainTable);
                    document.Add(new Paragraph("\n"));

                    // Consignor/Consignee Section
                    PdfPTable partyTable = new PdfPTable(2);
                    partyTable.WidthPercentage = 100;

                    PdfPCell consignorCell = new PdfPCell();
                    consignorCell.AddElement(new Paragraph("CONSIGNOR (FROM)", headerFont));
                    consignorCell.AddElement(new Paragraph(GetVal(docketInfo, "ConsignorName"), normalFont));
                    consignorCell.AddElement(new Paragraph(GetVal(docketInfo, "ConsignorAddress1"), normalFont));
                    consignorCell.AddElement(new Paragraph($"City: {GetVal(docketInfo, "ConsignorCityName")}", normalFont));
                    consignorCell.AddElement(new Paragraph($"Pincode: {GetVal(docketInfo, "ConsignorPincode")}", normalFont));
                    consignorCell.Padding = 10;
                    partyTable.AddCell(consignorCell);

                    PdfPCell consigneeCell = new PdfPCell();
                    consigneeCell.AddElement(new Paragraph("CONSIGNEE (TO)", headerFont));
                    consigneeCell.AddElement(new Paragraph(GetVal(docketInfo, "ConsigneeName"), normalFont));
                    consigneeCell.AddElement(new Paragraph(GetVal(docketInfo, "ConsigneeAddress1"), normalFont));
                    consigneeCell.AddElement(new Paragraph($"City: {GetVal(docketInfo, "ConsigneeCityName")}", normalFont));
                    consigneeCell.AddElement(new Paragraph($"Pincode: {GetVal(docketInfo, "ConsigneePincode")}", normalFont));
                    consigneeCell.Padding = 10;
                    partyTable.AddCell(consigneeCell);

                    document.Add(partyTable);
                    document.Add(new Paragraph("\n\n\n"));
                    
                    // Footer
                    Paragraph footer = new Paragraph("This is a computer generated document and does not require a signature.", normalFont);
                    footer.Alignment = Element.ALIGN_CENTER;
                    document.Add(footer);

                    document.Close();
                }

                return fileName;
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"[PdfGenerator] Error: {ex.Message}");
                return string.Empty;
            }
        }

        private static string GetVal(dynamic source, string key)
        {
            try {
                var dict = source as System.Collections.Generic.IDictionary<string, object>;
                if (dict != null && dict.ContainsKey(key)) return dict[key]?.ToString() ?? "N/A";
                
                // Fallback for dynamic properties
                var prop = source.GetType().GetProperty(key);
                if (prop != null) return prop.GetValue(source, null)?.ToString() ?? "N/A";
            } catch {}
            return "N/A";
        }

        private static void AddCell(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont));
            labelCell.Border = Rectangle.NO_BORDER;
            labelCell.PaddingBottom = 5;
            table.AddCell(labelCell);

            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont));
            valueCell.Border = Rectangle.NO_BORDER;
            valueCell.PaddingBottom = 5;
            table.AddCell(valueCell);
        }
    }
}
