using System;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace CompressTest
{
    class Program
    {
        static void Main(string[] args)
        {
            string sourceFile = @"C:\Users\USER\Desktop\TMS APP\WhatsApp Image 2026-02-25 at 14.34.38.jpeg";
            string targetFile = @"C:\Users\USER\Desktop\TMS APP\compressed_output.jpg";

            Console.WriteLine("Loading original image: " + sourceFile);
            
            using (var image = Image.Load(sourceFile))
            {
                // Exact logic from TmsReactAppRepository.cs
                if (image.Width > 1000 || image.Height > 1000)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions 
                    { 
                        Size = new Size(1000, 1000), 
                        Mode = ResizeMode.Max 
                    }));
                }
                
                image.Save(targetFile, new JpegEncoder { Quality = 62 });
            }

            var fileInfo = new FileInfo(targetFile);
            Console.WriteLine($"Compression finished! Final Size: {fileInfo.Length / 1024.0:F2} KB");
        }
    }
}
