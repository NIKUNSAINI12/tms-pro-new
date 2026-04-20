using Java.Net;
using Printing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.PlatformConfiguration;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using System.Net.Http;
using System.IO;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FileView : ContentPage
    {
        public FileView(DocketList docketList)
        {
            InitializeComponent();

            // Create an Image control
            //Image image = new Image
            //{
            //    Aspect = Aspect.AspectFit, // Adjust the aspect as needed
            //    VerticalOptions = LayoutOptions.FillAndExpand,
            //    HorizontalOptions = LayoutOptions.FillAndExpand


            //};

            //// Set the image source from a URL
            //image.Source = ImageSource.FromUri(new Uri(docketList.DocumentNamePath));
            //// Add the image to the content of the page
            //Content = new StackLayout
            //{
            //    Children = {
            //        image
            //    }
            //};
             string ext =  Path.GetExtension(docketList.DocumentNamePath);

            if(ext == ".pdf")
            {
                pdfView.IsPDF = true;
            }
            else
            {
                pdfView.IsPDF = false;
            }

            if (Device.RuntimePlatform == Device.Android)
            {
                pdfView.Uri = docketList.DocumentNamePath;
            }
            else
                pdfView.Source = docketList.DocumentNamePath;

        }
    }
}