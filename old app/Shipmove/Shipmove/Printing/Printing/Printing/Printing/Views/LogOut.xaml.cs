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
    public partial class LogOut : ContentPage
    {
        public LogOut()
        {
            InitializeComponent();
        }

        private async void btnLogOut_Clicked(object sender, EventArgs e)
        {
            Application.Current.Properties.Remove("LoginUserId");
            Application.Current.Properties.Remove("LoginUserName");
            Application.Current.Properties.Remove("CompanyName");
            Application.Current.Properties.Remove("Designation");
            Application.Current.Properties.Remove("LoginUserID");
            Application.Current.Properties.Remove("LoginUserPassword");
            Application.Current.Properties.Remove("LocationId");
            Application.Current.Properties.Remove("CompanyId");
            Application.Current.Properties.Remove("IsDriver");
            //
            await Application.Current.SavePropertiesAsync();

            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}