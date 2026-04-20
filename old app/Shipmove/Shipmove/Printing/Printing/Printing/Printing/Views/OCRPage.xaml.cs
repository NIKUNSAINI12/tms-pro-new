using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;
using Java.IO;
using Printing.Classes;
using System.IO;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OCRPage : ContentPage
    {
       static  string photoPath = "";
        string tessDataPath = Android.OS.Environment.ExternalStorageDirectory.AbsolutePath + "/tessdata/";
        public OCRPage()
        {
            InitializeComponent();
        }

        private async void btnCapture_Clicked(object sender, EventArgs e)
        {
            if (!MediaPicker.IsCaptureSupported)
            {
                await DisplayAlert("No Camera", ":( No camera avaialble.", "OK");
                return;
            }
            var mpo = new MediaPickerOptions()
            {
                Title = "Photo"
            };

            var file = await MediaPicker.CapturePhotoAsync(mpo);

            if (file == null)
            {
                return;
            }
            photoPath = Application.Current.Properties["LoginUserId"].ToString() + DateTime.Now.ToString("yy_MM_dd_HH_mm_ss") + "1.jpg";

            await LoadPhotoAsync(file);
            imgCapture.Source = photoPath;

            byte[] imageBytes = GetBytesFromImage(photoPath); // Load the image as byte array (e.g., from camera or gallery)
           var ocrService = DependencyService.Get<IOCRService>();
         //   var extractedText = await ocrService.ExtractTextFromImageAsync(new MemoryStream(imageBytes));
         //   lblContent.Text = extractedText;

        }
        private static byte[] GetBytesFromImage(string imagePath)
        {
            var imgFile = new Java.IO.File(imagePath);
            var stream = new FileInputStream(imgFile);
            var bytes = new byte[imgFile.Length()];
            //stream.Read(bytes);
            // return ResizeImageAndroid(bytes, 450, 450);
            return bytes;
        }

        async Task LoadPhotoAsync(FileResult photo)
        {

            if (photo == null)
            {
                photoPath = null;
                return;
            }

            var newfile = System.IO.Path.Combine(FileSystem.CacheDirectory, photo.FileName);

            using (var stream = await photo.OpenReadAsync())
            using (var newstream = System.IO.File.OpenWrite(newfile))
                await stream.CopyToAsync(newstream);

            photoPath = newfile;

        }
    }
}