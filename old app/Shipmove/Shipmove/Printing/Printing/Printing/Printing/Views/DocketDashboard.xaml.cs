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
    public partial class DocketDashboard : ContentPage
    {
        public DocketDashboard()
        {
            InitializeComponent();
        }

        private async void btnDocketTracking_Clicked(object sender, EventArgs e)
        {

            var frm = new DocketTracking();
            await Navigation.PushAsync(frm);
        }
        private async void btnScanPOD_Clicked(object sender, EventArgs e)
        {
            var frm = new ScanPOD();
            await Navigation.PushAsync(frm);
        }
        private async void btnBarcode_Clicked(object sender, EventArgs e)
        {
            var frm = new ScanBox_Test("");
            await Navigation.PushAsync(frm);
        }
        private async void btnQuickDocket_Clicked(object sender, EventArgs e)
        {
            var frm = new QuickDocket();
            await Navigation.PushAsync(frm);
        }

        private async void btnQuickDocketList_Clicked(object sender, EventArgs e)
        {
            var frm = new QuickDocketList();
            await Navigation.PushAsync(frm);
        }
    }
}