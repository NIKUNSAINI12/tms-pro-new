
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Printing.Classes

{
    public class OCRService : IOCRService
    {
        private string tessDataPath = Android.OS.Environment.ExternalStorageDirectory.AbsolutePath + "/tessdata/";

        //public async Task<string> ExtractTextFromImageAsync(Stream imageStream)
        //{
        //    using (var engine = new TesseractEngine(tessDataPath, "eng", EngineMode.Default))
        //    {
        //        using (var image = Tesseract.Pix.LoadFromMemory(ReadFully(imageStream)))
        //        {
        //            using (var page = engine.Process(image))
        //            {
        //                var extractedText = page.GetText();
        //                return extractedText;
        //            }
        //        }
        //    }
        //}
        private byte[] ReadFully(Stream input)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                input.CopyTo(ms);
                return ms.ToArray();
            }
        }


    }
}
