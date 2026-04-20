using Printing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BluetoothPage : ContentPage
    {
        public BluetoothPage()
        {
            InitializeComponent();

           // GetDeviceList();
        }

        //private void GetDeviceList()
        //{
        //    IPrintService service = DependencyService.Get<IPrintService>();
        //    var getDeviceList = service.GetDeviceList();

        //    if (getDeviceList == null)
        //        return;

        //    if (getDeviceList.Count==0)
        //    {
        //        App.Current.MainPage.DisplayAlert("Alert", "No Bluetooth Device found", "Ok");
        //    }
        //    else
        //    {
        //        MyDevicePicker.ItemsSource = new List<string>(getDeviceList);
        //    }
        //}

        void Prntbutton_Clicked(System.Object sender, System.EventArgs e)
        {
            IPrintService service = DependencyService.Get<IPrintService>();

            selectedDevice =Application.Current.Properties["Printer"].ToString();

            //service.BluetoothPrint(selectedDevice, "");
        }


        public string selectedDevice;
        void MyDevicePicker_SelectedIndexChanged(System.Object sender, System.EventArgs e)
        {
            selectedDevice = ((Picker)sender).SelectedItem as string;
        }
    }
}