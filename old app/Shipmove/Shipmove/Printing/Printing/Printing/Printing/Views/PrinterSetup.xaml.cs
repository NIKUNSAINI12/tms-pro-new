//using Java.Lang;
//using Java.Util;
using Printing.Classes;
using Printing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.Media.MediaDrm;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PrinterSetup : ContentPage
    {
        List<string> myDevice = new List<string>();
        List<string> myPaperSize = new List<string>();
        List<string> myScanningMode = new List<string>();
        CommonAPI _commonAPI = new CommonAPI();
        public PrinterSetup()
        {
            InitializeComponent();
            GetDeviceList();
            GetPaperSizeList();
            
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                if (Application.Current.Properties.ContainsKey("Printer"))
                {
                    if (Application.Current.Properties["Printer"].ToString() !="")
                    {
                        int index = -1;
                        foreach (var item in myDevice)
                        {
                            index = index +1;
                            if (item == Application.Current.Properties["Printer"].ToString())
                            {
                                MyDevicePicker.SelectedIndex = index;
                            }
                        }

                    }
                }

                if (Application.Current.Properties.ContainsKey("PaperSize"))
                {
                    if (Application.Current.Properties["PaperSize"].ToString() !="")
                    {
                        int index = -1;
                        foreach (var item in myDevice)
                        {
                            index = index +1;
                            if (item == Application.Current.Properties["PaperSize"].ToString())
                            {
                                MyPaperSizePicker.SelectedIndex = index;
                            }
                        }

                    }
                }

                GetScanningModeList();
                if (Application.Current.Properties.ContainsKey("ScanningMode"))
                {
                    if (Application.Current.Properties["ScanningMode"].ToString() !="")
                    {
                        int index = -1;
                        foreach (var item in myScanningMode)
                        {
                            index = index +1;
                            if (item == Application.Current.Properties["ScanningMode"].ToString())
                            {
                                MyScanningModePicker.SelectedIndex = index;
                            }
                        }

                    }
                }

            }
            catch (Exception ex)
            {
              await  App.Current.MainPage.DisplayAlert("Alert", ex.Message, "Ok");

            }
        }
        private void GetPaperSizeList()
        {
            myPaperSize.Add("SIZE 60 mm,35 mm");
            myPaperSize.Add("SIZE 60 mm,60 mm");
            myPaperSize.Add("SIZE 85 mm,85 mm");
            MyPaperSizePicker.ItemsSource = myPaperSize;
        }
        private void GetScanningModeList()
        {
            myScanningMode.Add("HD Mobile Scanner");
            myScanningMode.Add("Mobile");
            MyScanningModePicker.ItemsSource = myScanningMode;
        }

        //
        private void GetDeviceList()
        {
           
            try
            {
                IPrintService service = DependencyService.Get<IPrintService>();
                var getDeviceList = service.GetDeviceList();

                if (getDeviceList == null)
                    return;

                if (getDeviceList.Count==0)
                {
                    //App.Current.MainPage.DisplayAlert("Alert", "No Bluetooth Device found", "Ok");
                }
                else
                {
                    myDevice = new List<string>(getDeviceList);
                    MyDevicePicker.ItemsSource = myDevice;
                }

            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Alert", ex.Message, "Ok");

            }
            
        }

        void MyDevicePicker_SelectedIndexChanged(System.Object sender, System.EventArgs e)
        {
            try
            {
                _commonAPI.addProperties("Printer", ((Picker)sender).SelectedItem as string);
            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Alert", ex.Message, "Ok");
            }
            
        }
        void MyPaperSizePicker_SelectedIndexChanged(System.Object sender, System.EventArgs e)
        {
            try
            {
                _commonAPI.addProperties("PaperSize", ((Picker)sender).SelectedItem as string);
            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Alert", ex.Message, "Ok");
            }
        }
        void MyScanningModePicker_SelectedIndexChanged(System.Object sender, System.EventArgs e)
        {
            try
            {
                _commonAPI.addProperties("ScanningMode", ((Picker)sender).SelectedItem as string);
            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Alert", ex.Message, "Ok");
            }
        }
    }
}