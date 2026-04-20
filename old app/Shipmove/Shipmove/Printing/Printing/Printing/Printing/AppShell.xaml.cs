using Printing.Classes;
using Printing.Models;
using Printing.ViewModels;
using Printing.Views;
using System;
using System.Collections.Generic;
using System.Drawing;
using Xamarin.Forms;

namespace Printing
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        CommonAPI _commonAPI = new CommonAPI();
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        }

        public void SetMenuAccess(ModelMenu modelMenu)
        {
            try
            {
                menuPRS.IsVisible = true;//  modelMenu.IsPRS;
                menuDRS.IsVisible = false;// modelMenu.IsDRS;
                menuLoadingSheet.IsVisible = false;// modelMenu.IsLoadingSheet;
                menuStockUpdate.IsVisible =false;// modelMenu.IsStockUpdate;
                menuDocket.IsVisible = modelMenu.IsDocket;
                menuTripsheet.IsVisible =false;// modelMenu.IsTripsheet;
                //menuDriver.IsVisible = modelMenu.IsDriver;
                //menuScanBox.IsVisible = modelMenu.IsScanBox;
                // menuPrinterSetup.IsVisible = modelMenu.IsPrinterSetup;
                // menuScanBox_Test.IsVisible = true;
                //  menuPrinterSetupTest.IsVisible = false;
                //imglogo.Source = new UriImageSource
                //{
                //    Uri = new Uri("http://103.13.97.213/CJDarcl_Test/assets/images/logo.png")
                //};
            }
            catch (Exception ex)
            {
            }
        }
        public void SetLabel()
        {
            try
            {
                if (Application.Current.Properties.ContainsKey("LoginUserName"))
                {
                    lblFlyoutUserName.Text = Application.Current.Properties["LoginUserName"].ToString();
                }
                if (Application.Current.Properties.ContainsKey("Designation"))
                {
                    lblFlyoutUserDesignation.Text = Application.Current.Properties["Designation"].ToString();
                }
                if (Application.Current.Properties.ContainsKey("CompanyName"))
                {
                    lblFlyoutUserCompanyName.Text = Application.Current.Properties["CompanyName"].ToString();
                }

             }
            catch (Exception ex)
            {
            }
        }
        private async void OnMenuItemClicked(object sender, EventArgs e)
        {

          //  await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
