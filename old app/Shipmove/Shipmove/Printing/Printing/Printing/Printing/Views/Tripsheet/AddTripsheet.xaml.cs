using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Printing.Views.Tripsheet
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AddTripsheet : ContentPage
	{
        CommonAPI _commonAPI = new CommonAPI();
        private AutocompleteViewModel viewModel;
        bool lstCustomerTab = false;
        bool lstVehicleTab = false;

        public AddTripsheet ()
		{
			InitializeComponent ();
            viewModel = new AutocompleteViewModel();
            BindingContext = viewModel;
        }
        private void txtReset_Clicked(object sender, EventArgs e)
        {
            Reset();
        }
        private void Reset()
        {
            lblVehicleMode.Text = "";
            lblVehicleType.Text ="";
            lblVendorName.Text = "";
            autocompleteCustomer.Text="";
            autocompleteVehicle.Text="";
            viewModel.CustomerId ="";
            viewModel.VehicleId ="";
            txtManualTripNo.Text="";
            CustomerSuggestionsListView.ItemsSource = null;
            CustomerSuggestionsListView.IsVisible = false;
            VehicleSuggestionsListView.ItemsSource = null;
            VehicleSuggestionsListView.IsVisible = false;
        }

        private async void OnCustomerSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    CustomerSuggestionsListView.ItemsSource = null;
                    CustomerSuggestionsListView.IsVisible = false;
                    viewModel.CustomerId = "";
                    return;
                }

                await viewModel.GetAutocompleteCustomers(e.NewTextValue, Application.Current.Properties["CompanyId"].ToString());
                if (viewModel.Customers.Count > 0)
                {
                    if (lstCustomerTab == false)
                    {
                        CustomerSuggestionsListView.IsVisible = true;
                        CustomerSuggestionsListView.ItemsSource = viewModel.Customers;
                    }
                    lstCustomerTab = false;
                }
                else
                {
                    CustomerSuggestionsListView.ItemsSource = null;
                    CustomerSuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private void CustomerSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (CustomerSuggestionsListView.SelectedItem != null && CustomerSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstCustomerTab = true;
                    autocompleteCustomer.Text = selectedItem.Description;
                    viewModel.CustomerId = selectedItem.Value;
                }
                CustomerSuggestionsListView.IsVisible = false;
            }
            catch(Exception ex)
            {
                DisplayAlert("Alert", ex.Message, "OK");
            }

        }

        private async void OnVehicleSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    VehicleSuggestionsListView.ItemsSource = null;
                    VehicleSuggestionsListView.IsVisible = false;
                    viewModel.VehicleId = "";
                    lblVehicleMode.Text = "";
                    lblVehicleType.Text ="";
                    lblVendorName.Text = "";

                    return;
                }

                await viewModel.GetAutocompleteVehicles(e.NewTextValue, Application.Current.Properties["LocationId"].ToString());
                if (viewModel.Vehicles.Count > 0)
                {
                    if (lstVehicleTab == false)
                    {
                        VehicleSuggestionsListView.IsVisible = true;
                        VehicleSuggestionsListView.ItemsSource = viewModel.Vehicles;
                    }
                    lstVehicleTab = false;
                }
                else
                {
                    VehicleSuggestionsListView.ItemsSource = null;
                    VehicleSuggestionsListView.IsVisible = false;
                    viewModel.VehicleId = "";
                }
            }
            catch(Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private async void VehicleSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (VehicleSuggestionsListView.SelectedItem != null && VehicleSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstVehicleTab = true;
                    autocompleteVehicle.Text = selectedItem.Name;
                    viewModel.VehicleId = selectedItem.Value;
                    await viewModel.GetVehicleGetById(viewModel.VehicleId);

                    lblVehicleMode.Text = "";
                    lblVehicleType.Text ="";
                    lblVendorName.Text = "";

                    if (viewModel.Vehicle != null)
                    {
                        if(viewModel.Vehicle.DriverCount != 1)
                        {
                            if (viewModel.Vehicle.DriverCount == 0)
                            {
                                await DisplayAlert("Alert", "Vehicle is not mapped with driver, Please map the driver ", "OK");
                            }
                            else if (viewModel.Vehicle.DriverCount > 1)
                            {
                                await DisplayAlert("Alert", "One more drivers have been mapped with vehicle, Please map the single driver ", "OK");
                            }
                            viewModel.VehicleId ="";
                            autocompleteVehicle.Text="";
                            VehicleSuggestionsListView.IsVisible = false;
                            return;
                        }


                        lblVehicleMode.Text = viewModel.Vehicle.VendorTypeName;
                        lblVehicleType.Text =viewModel.Vehicle.VehicleTypeName;
                        lblVendorName.Text = viewModel.Vehicle.VendorName;
                    }
                }
                VehicleSuggestionsListView.IsVisible = false;
            }
            catch(Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");

            }

        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {

            if(viewModel.CustomerId == "")
            {
                DisplayAlert("Alert", "Please select customer", "OK");
                autocompleteCustomer.Focus();
                return;
            }
            if (viewModel.VehicleId == "")
            {
                DisplayAlert("Alert", "Please select vehicle", "OK");
                autocompleteVehicle.Focus();
                return;
            }

            var con = await this.DisplayAlert("Alert!", "Do you want to create tripsheet?", "Yes", "No");

            if (!con)
            {
                return;
            }

            string url = _commonAPI.API_URL() + "CreateTripsheet";

            var _Client = new HttpClient();

            TripsheetApi Mainobj = new TripsheetApi();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.CustomerId =viewModel.CustomerId;
            Mainobj.VehicleId =viewModel.VehicleId;
            Mainobj.ManualTripsheetNo =txtManualTripNo.Text;

            if(Mainobj.ManualTripsheetNo =="")
            {
                Mainobj.ManualTripsheetNo = "NA";
            }

            Mainobj.EntryBy =Application.Current.Properties["LoginUserId"].ToString();

            var json = JsonConvert.SerializeObject(Mainobj);
            HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            httpContent.Headers.Add("client-id", Application.Current.Properties["LoginUserID"].ToString());
            httpContent.Headers.Add("client-secret", Application.Current.Properties["LoginUserPassword"].ToString());
            var response = await _Client.PostAsync(url, httpContent);

            if (response.IsSuccessStatusCode)
            {
                var httpResponseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JsonConvert.DeserializeObject<DocketCartonListByTripsheetResponse>(httpResponseBody);

                if (jsonResponse.IsSuccess)
                {
                    await DisplayAlert("Alert", "Record submitted successfully", "OK");
                    Reset();
                    await Shell.Current.GoToAsync("//Tripsheet.TripsheetList");
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }
            else
            {
                await DisplayAlert("Alert", "Error in submission", "OK");
            }

        }
    }
}