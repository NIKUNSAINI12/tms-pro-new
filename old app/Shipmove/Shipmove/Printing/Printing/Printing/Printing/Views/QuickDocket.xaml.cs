using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.ViewModels;
using Printing.Views.Tripsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.App.Assist.AssistStructure;
using static Android.Provider.DocumentsContract;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QuickDocket : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private AutocompleteViewModel viewModel;
        bool lstCustomerTab = false;
        bool lstConsigneeTab = false;
        bool lstConsignorTab = false;
        bool lstToPincodeTab = false;
        bool lstVehicleTab = false;
        bool lstToLocationTab = false;
        bool lstFromCityTab = false;
        bool lstToCityTab = false;

        public  QuickDocket()
        {
            InitializeComponent();
            viewModel = new AutocompleteViewModel();
            BindingContext = viewModel;
            Init();

       }
        private async void Init()
        {
            try
            {

              await viewModel.Reset();
                txtDocketNo.Text ="";
                txtFromCity.Text ="";
                txtToCity.Text ="";
                txtToLocation.Text ="";
                lblFromLocation.Text ="";
                autocompleteCustomer.Text ="";
                autocompleteConsignor.Text ="";
                autocompleteConsignee.Text ="";
                autocompleteToPincode.Text="";

                await viewModel.GetDocketConfig(Application.Current.Properties["LoginUserId"].ToString());

                if (viewModel.modelDocketConfig != null)
                {
                    lblFromLocation.Text = viewModel.modelDocketConfig.LocationName;
                    viewModel.FromLocationId = viewModel.modelDocketConfig.LocationId;

                    if (viewModel.modelDocketConfig.IsComputerized)
                    {
                        txtDocketNo.IsReadOnly = true;
                        txtDocketNo.Text="System Generated";
                        txtDocketNo.TextColor = Color.Red;
                        txtDocketNo.FontSize = 15;
                        txtDocketNo.FontAttributes = FontAttributes.Bold;
                    }
                    else
                    {
                        txtDocketNo.IsReadOnly = false;
                        txtDocketNo.Text="";
                        txtDocketNo.TextColor = Color.Red;
                        txtDocketNo.FontSize = 15;
                        txtDocketNo.FontAttributes = FontAttributes.Bold;
                    }

                    if (viewModel.modelDocketConfig.FromCity =="FromLocation" ||
                        viewModel.modelDocketConfig.FromCity =="FromConsignee")
                    {
                        txtFromCity.IsEnabled = false;
                        txtFromCity.TextColor = Color.Green;
                        txtFromCity.FontSize = 15;
                        txtFromCity.FontAttributes = FontAttributes.Bold;

                        if (viewModel.modelDocketConfig.FromCity =="FromLocation")
                        {
                            await viewModel.GetCityListByLocationId(viewModel.modelDocketConfig.LocationId);
                            txtFromCity.Text ="";
                            viewModel.FromCityId = "";

                            if (viewModel.modelCity != null)
                            {
                                txtFromCity.Text =viewModel.modelCity.Name;
                                viewModel.FromCityId = viewModel.modelCity.Value;
                            }
                        }
                    }
                    if (viewModel.modelDocketConfig.ToCity =="FromLocation" ||
                        viewModel.modelDocketConfig.ToCity =="FromConsignee")
                    {
                        txtToCity.IsEnabled = false;
                        txtToCity.TextColor = Color.Green;
                        txtToCity.FontSize = 15;
                    }

                    if (viewModel.modelDocketConfig.IsToPincode)
                    {
                        slToPincode.IsVisible = true;
                        txtToLocation.IsEnabled = false;
                        txtToLocation.TextColor = Color.Green;
                        txtToLocation.FontSize = 15;
                    }
                    else
                    {
                        slToPincode.IsVisible = false;
                        txtToLocation.IsEnabled = true;
                        txtToLocation.FontSize = 15;
                    }

                    await viewModel.GetPaybas(Application.Current.Properties["LoginUserId"].ToString());

                    pckPaybas.ItemsSource = null;
                    pckPaybas.ItemsSource = viewModel.Paybass;

                    await viewModel.GetTransportMode(Application.Current.Properties["LoginUserId"].ToString());

                    pckTransportMode.ItemsSource = null;
                    pckTransportMode.ItemsSource = viewModel.Transports;

                    await viewModel.GetServices(Application.Current.Properties["LoginUserId"].ToString());

                    pckServices.ItemsSource = null;
                    pckServices.ItemsSource = viewModel.Services;

                }
            }
            catch (Exception ex)
            {

            }
        }

        private async void OntxtToCityTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (!txtToCity.IsEnabled)
                    return;

                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    ToCitySuggestionsListView.ItemsSource = null;
                    ToCitySuggestionsListView.IsVisible = false;
                    viewModel.ToCityId = "";
                    return;
                }

                await viewModel.GetCityAutocomplete(e.NewTextValue);
                if (viewModel.Citys.Count > 0)
                {
                    if (lstToCityTab == false)
                    {
                        ToCitySuggestionsListView.IsVisible = true;
                        ToCitySuggestionsListView.ItemsSource = viewModel.Citys;
                    }
                    lstToCityTab = false;
                }
                else
                {
                    ToCitySuggestionsListView.ItemsSource = null;
                    ToCitySuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void ToCitySuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (ToCitySuggestionsListView.SelectedItem != null && ToCitySuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstToCityTab = true;

                    txtToCity.Text = selectedItem.Name;
                    viewModel.ToCityId = selectedItem.Value;

                }
                ToCitySuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void OntxtFromCityTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!txtFromCity.IsEnabled)
                    return;


                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    FromCitySuggestionsListView.ItemsSource = null;
                    FromCitySuggestionsListView.IsVisible = false;
                    viewModel.FromCityId = "";
                    return;
                }

                await viewModel.GetCityAutocomplete(e.NewTextValue);
                if (viewModel.Citys.Count > 0)
                {
                    if (lstFromCityTab == false)
                    {
                        FromCitySuggestionsListView.IsVisible = true;
                        FromCitySuggestionsListView.ItemsSource = viewModel.Citys;
                    }
                    lstFromCityTab = false;
                }
                else
                {
                    FromCitySuggestionsListView.ItemsSource = null;
                    FromCitySuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void FromCitySuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (FromCitySuggestionsListView.SelectedItem != null && FromCitySuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstFromCityTab = true;

                    txtFromCity.Text = selectedItem.Name;
                    viewModel.FromCityId = selectedItem.Value;

                }
                FromCitySuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void OntxtToLocationTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!txtToLocation.IsEnabled)
                    return;

                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    ToLocationSuggestionsListView.ItemsSource = null;
                    ToLocationSuggestionsListView.IsVisible = false;
                    viewModel.ToLocationId = "";
                    return;
                }

                await viewModel.GetAutocompleteLocation(e.NewTextValue);
                if (viewModel.Locations.Count > 0)
                {
                    if (lstToLocationTab == false)
                    {
                        ToLocationSuggestionsListView.IsVisible = true;
                        ToLocationSuggestionsListView.ItemsSource = viewModel.Locations;
                    }
                    lstToLocationTab = false;
                }
                else
                {
                    ToLocationSuggestionsListView.ItemsSource = null;
                    ToLocationSuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void ToLocationSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (ToLocationSuggestionsListView.SelectedItem != null && ToLocationSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstToLocationTab = true;

                    txtToLocation.Text = selectedItem.Name;
                    viewModel.ToLocationId = selectedItem.Value;

                    if (viewModel.modelDocketConfig.ToCity =="FromLocation")
                    {
                        await viewModel.GetCityListByLocationId(selectedItem.Value);
                        txtToCity.Text ="";
                        viewModel.ToCityId = "";

                        if (viewModel.modelCity != null)
                        {
                            txtToCity.Text =viewModel.modelCity.Name;
                            viewModel.ToCityId = viewModel.modelCity.Value;
                        }
                    }

                }
                ToLocationSuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private async void OnToPincodeSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    ToPincodeSuggestionsListView.ItemsSource = null;
                    ToPincodeSuggestionsListView.IsVisible = false;
                    viewModel.ToPincodeId = "";
                    return;
                }

                await viewModel.GetAutocompletePincodes(e.NewTextValue, Application.Current.Properties["LoginUserId"].ToString());
                if (viewModel.Pincodes.Count > 0)
                {
                    if (lstToPincodeTab == false)
                    {
                        ToPincodeSuggestionsListView.IsVisible = true;
                        ToPincodeSuggestionsListView.ItemsSource = viewModel.Pincodes;
                    }
                    lstToPincodeTab = false;
                }
                else
                {
                    ToPincodeSuggestionsListView.ItemsSource = null;
                    ToPincodeSuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void ToPincodeSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (ToPincodeSuggestionsListView.SelectedItem != null && ToPincodeSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstToPincodeTab = true;
                    autocompleteToPincode.Text = selectedItem.Name;
                    viewModel.ToPincodeId = selectedItem.Value;

                    await viewModel.GetPincodeGetById(selectedItem.Name);
                    txtToLocation.Text ="";
                    viewModel.ToLocationId = "";

                    if (viewModel.modelPincode != null)
                    {
                        txtToLocation.Text =viewModel.modelPincode.LocationName;
                        viewModel.ToLocationId = viewModel.modelPincode.LocationId;
                    }

                    if (viewModel.modelDocketConfig.ToCity =="FromLocation")
                    {
                        await viewModel.GetCityListByLocationId(viewModel.modelPincode.LocationId);
                        txtToCity.Text ="";
                        viewModel.ToCityId = "";

                        if (viewModel.modelCity != null)
                        {
                            txtToCity.Text =viewModel.modelCity.Name;
                            viewModel.ToCityId = viewModel.modelCity.Value;
                        }
                    }

                }
                ToPincodeSuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private async void OnConsignorSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (chkConsignorWalking.IsChecked == true)
                {
                    lstConsignorTab = false;
                    ConsignorSuggestionsListView.ItemsSource = null;
                    ConsignorSuggestionsListView.IsVisible = false;
                    return;
                }

                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    ConsignorSuggestionsListView.ItemsSource = null;
                    ConsignorSuggestionsListView.IsVisible = false;
                    viewModel.ConsignorId = "";
                    return;
                }

                await viewModel.GetAutocompleteCustomers(e.NewTextValue, Application.Current.Properties["CompanyId"].ToString());
                if (viewModel.Customers.Count > 0)
                {
                    if (lstConsignorTab == false)
                    {
                        ConsignorSuggestionsListView.IsVisible = true;
                        ConsignorSuggestionsListView.ItemsSource = viewModel.Customers;
                    }
                    lstConsignorTab = false;
                }
                else
                {
                    ConsignorSuggestionsListView.ItemsSource = null;
                    ConsignorSuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void ConsignorSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (ConsignorSuggestionsListView.SelectedItem != null && ConsignorSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstConsignorTab = true;
                    autocompleteConsignor.Text = selectedItem.Description;
                    viewModel.ConsignorId = selectedItem.Value;

                    if (viewModel.modelDocketConfig.ToCity =="FromConsignee")
                    {
                        await viewModel.GetCityListByLocationId(viewModel.ConsignorId);
                        txtFromCity.Text ="";
                        viewModel.FromCityId = "";

                        if (viewModel.modelCity != null)
                        {
                            txtFromCity.Text =viewModel.modelCity.Name;
                            viewModel.FromCityId = viewModel.modelCity.Value;
                        }
                    }

                }
                ConsignorSuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }

        }
        private async void OnConsigneeSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (chkConsigneeWalking.IsChecked == true)
                {
                    lstConsigneeTab = false;
                    ConsigneeSuggestionsListView.ItemsSource = null;
                    ConsigneeSuggestionsListView.IsVisible = false;
                    return;
                }
                if (string.IsNullOrEmpty(e.NewTextValue))
                {
                    ConsigneeSuggestionsListView.ItemsSource = null;
                    ConsigneeSuggestionsListView.IsVisible = false;
                    viewModel.ConsigneeId = "";
                    return;
                }

                await viewModel.GetAutocompleteCustomers(e.NewTextValue, Application.Current.Properties["CompanyId"].ToString());
                if (viewModel.Customers.Count > 0)
                {
                    if (lstConsigneeTab == false)
                    {
                        ConsigneeSuggestionsListView.IsVisible = true;
                        ConsigneeSuggestionsListView.ItemsSource = viewModel.Customers;
                    }
                    lstConsigneeTab = false;
                }
                else
                {
                    ConsigneeSuggestionsListView.ItemsSource = null;
                    ConsigneeSuggestionsListView.IsVisible = false;
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void ConsigneeSuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null)
                    return;

                // Reset background color for previously selected item
                if (ConsigneeSuggestionsListView.SelectedItem != null && ConsigneeSuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
                {
                    selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                    lstConsigneeTab = true;
                    autocompleteConsignee.Text = selectedItem.Description;
                    viewModel.ConsigneeId = selectedItem.Value;

                    if (viewModel.modelDocketConfig.ToCity =="FromConsignee")
                    {
                        await viewModel.GetCityListByLocationId(viewModel.ConsigneeId);

                        txtToCity.Text ="";
                        viewModel.ToCityId = "";

                        if (viewModel.modelCity != null)
                        {
                            txtToCity.Text =viewModel.modelCity.Name;
                            viewModel.ToCityId = viewModel.modelCity.Value;
                        }
                    }
                }
                ConsigneeSuggestionsListView.IsVisible = false;
            }
            catch (Exception ex)
            {
               await  DisplayAlert("Alert", ex.Message, "OK");
            }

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
            catch (Exception ex)
            {
                DisplayAlert("Alert", ex.Message, "OK");
            }

        }

        private void txtReset_Clicked(object sender, EventArgs e)
        {
            Reset();
        }

        private void Reset()
        {
            autocompleteCustomer.Text="";
            viewModel.CustomerId ="";
            viewModel.ConsignorId ="";
            viewModel.ConsigneeId ="";
            viewModel.VehicleId ="";
            viewModel.FromLocationId ="";
            viewModel.ToLocationId ="";
            viewModel.FromCityId ="";
            viewModel.ToCityId ="";
            viewModel.ToPincodeId ="";
            viewModel.PaybasId ="";
            viewModel.TransportModeId ="";

            txtDocketNo.Text="";
            autocompleteCustomer.Text="";
            autocompleteConsignor.Text="";
            autocompleteConsignee.Text="";
            lblFromLocation.Text="";
            autocompleteToPincode.Text="";
            txtToLocation.Text="";
            txtFromCity.Text="";
            txtToCity.Text="";
            txtNoofPkt.Text="";
            txtActualWeight.Text="";

            CustomerSuggestionsListView.ItemsSource = null;
            CustomerSuggestionsListView.IsVisible = false;

            ConsignorSuggestionsListView.ItemsSource = null;
            ConsignorSuggestionsListView.IsVisible = false;

            ConsigneeSuggestionsListView.ItemsSource = null;
            ConsigneeSuggestionsListView.IsVisible = false;

            ToPincodeSuggestionsListView.ItemsSource = null;
            ToPincodeSuggestionsListView.IsVisible = false;

            ToLocationSuggestionsListView.ItemsSource = null;
            ToLocationSuggestionsListView.IsVisible = false;

            FromCitySuggestionsListView.ItemsSource = null;
            FromCitySuggestionsListView.IsVisible = false;

            ToCitySuggestionsListView.ItemsSource = null;
            ToCitySuggestionsListView.IsVisible = false;

            chkConsigneeWalking.IsChecked = false;
            chkConsignorWalking.IsChecked = false;

        }

        private void chkConsignorWalking_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            autocompleteConsignor.Text = "";
            viewModel.ConsignorId ="";

            if (viewModel.modelDocketConfig.FromCity =="FromConsignee")
            {
                txtFromCity.Text="";
                viewModel.FromCityId="";

                if (chkConsignorWalking.IsChecked)
                {
                    txtFromCity.IsEnabled = true;
                    txtFromCity.TextColor = Color.Black;
                    txtFromCity.FontSize = 15;
                }
                else
                {
                    txtFromCity.IsEnabled = false;
                    txtFromCity.TextColor = Color.Green;
                    txtFromCity.FontSize = 15;
                    txtFromCity.FontAttributes = FontAttributes.Bold;
                }

            }
        }

        private void chkConsigneeWalking_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            autocompleteConsignee.Text="";
            viewModel.ConsigneeId="";

            if (viewModel.modelDocketConfig.FromCity =="FromConsignee")
            {
                txtToCity.Text="";
                viewModel.ToCityId="";
                if (chkConsigneeWalking.IsChecked)
                {
                    txtToCity.IsEnabled = true;
                    txtToCity.TextColor = Color.Black;
                    txtToCity.FontSize = 15;
                }
                else
                {
                    txtToCity.IsEnabled = false;
                    txtToCity.TextColor = Color.Green;
                    txtToCity.FontSize = 15;
                    txtToCity.FontAttributes = FontAttributes.Bold;
                }
            }
        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {
            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
                return;
            }
            if (string.IsNullOrEmpty(txtDocketNo.Text))
            {
                await DisplayAlert("Alert", "Please Enter Docket No", "OK");
                txtDocketNo.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.PaybasId))
            {
                await DisplayAlert("Alert", "Paybas can't be blank", "OK");
                pckPaybas.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.TransportModeId))
            {
                await DisplayAlert("Alert", "Transport Mode can't be blank", "OK");
                pckTransportMode.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.ServiceTypeId))
            {
                await DisplayAlert("Alert", "Service Type can't be blank", "OK");
                pckServices.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.CustomerId))
            {
                await DisplayAlert("Alert", "Customer can't be blank", "OK");
                autocompleteCustomer.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.ConsignorId) && !chkConsignorWalking.IsChecked)
            {
                await DisplayAlert("Alert", "Consignor can't be blank", "OK");
                autocompleteConsignor.Focus();
                return;
            }
            if (string.IsNullOrEmpty(autocompleteConsignor.Text) && chkConsignorWalking.IsChecked)
            {
                await DisplayAlert("Alert", "Consignor can't be blank", "OK");
                autocompleteConsignor.Focus();
                return;
            }
            if (string.IsNullOrEmpty(viewModel.ConsigneeId) && !chkConsigneeWalking.IsChecked)
            {
                await DisplayAlert("Alert", "Consignee can't be blank", "OK");
                autocompleteConsignee.Focus();
                return;
            }
            if (string.IsNullOrEmpty(autocompleteConsignee.Text) && chkConsigneeWalking.IsChecked)
            {
                await DisplayAlert("Alert", "Consignee can't be blank", "OK");
                autocompleteConsignee.Focus();
                return;
            }

            if (string.IsNullOrEmpty(viewModel.FromLocationId))
            {
                await DisplayAlert("Alert", "From Location can't be blank", "OK");
                return;
            }
            if (string.IsNullOrEmpty(viewModel.ToLocationId))
            {
                await DisplayAlert("Alert", "To Location can't be blank", "OK");
                txtToLocation.Focus();

                return;
            }
            if (viewModel.modelDocketConfig.IsToPincode)
            {
                if (string.IsNullOrEmpty(viewModel.ToPincodeId))
                {
                    await DisplayAlert("Alert", "To Pincode can't be blank", "OK");
                    autocompleteToPincode.Focus();
                    return;
                }
            }
            if (string.IsNullOrEmpty(txtNoofPkt.Text))
            {
                await DisplayAlert("Alert", "No. of Pkt can't be blank", "OK");
                txtNoofPkt.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtActualWeight.Text))
            {
                await DisplayAlert("Alert", "Actual Weight can't be blank", "OK");
                txtActualWeight.Focus();
                return;
            }

            if (chkConsignorWalking.IsChecked)
            {
                viewModel.ConsignorId = "1";
            }
            if (chkConsigneeWalking.IsChecked)
            {
                viewModel.ConsigneeId = "1";
            }

            if (!viewModel.modelDocketConfig.IsToPincode)
                viewModel.ToPincodeId = "0";


            var con = await this.DisplayAlert("Alert!", "Do you want to submit?", "Yes", "No");

            if (!con)
            {
                return;
            }
            string url = _commonAPI.API_URL() + "QuickDocket";
            var _Client = new HttpClient();

            ModelMainApi Mainobj = new ModelMainApi();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.UserId =Application.Current.Properties["LoginUserId"].ToString();
            Mainobj.DocketNo = txtDocketNo.Text;
            Mainobj.CustomerId = viewModel.CustomerId;
            Mainobj.ConsigneeId = viewModel.ConsigneeId;
            Mainobj.ConsignorId = viewModel.ConsignorId;
            Mainobj.FromLocationId = viewModel.FromLocationId;
            Mainobj.ToLocationId = viewModel.ToLocationId;
            Mainobj.FromCityId = viewModel.FromCityId;
            Mainobj.ToCityId = viewModel.ToCityId;
            Mainobj.ToPincodeId = viewModel.ToPincodeId;
            Mainobj.PaybasId = viewModel.PaybasId;
            Mainobj.TransportModeId = viewModel.TransportModeId;
            Mainobj.NoofPkt = Convert.ToInt32(txtNoofPkt.Text);
            Mainobj.ActualWeight = Convert.ToDecimal(txtActualWeight.Text);
            Mainobj.IsConsignorWalking = chkConsignorWalking.IsChecked;
            Mainobj.IsConsigneeWalking = chkConsigneeWalking.IsChecked;
            Mainobj.ConsignorName = autocompleteConsignor.Text;
            Mainobj.ConsigneeName = autocompleteConsignee.Text;
            Mainobj.ServiceTypeId = viewModel.ServiceTypeId;
            //

            Mainobj.EntryBy =Application.Current.Properties["LoginUserId"].ToString();

            if (txtDocketNo.Text=="System Generated")
            {
                Mainobj.DocketType ="CMP";
            }
            else
            {
                Mainobj.DocketType ="";
            }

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
                    await Navigation.PopAsync();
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

        private void pckPaybas_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModelAutoCompleteResult item = ((Picker)sender).SelectedItem as ModelAutoCompleteResult;

            if (item != null)
            {
                viewModel.PaybasId = item.Value;
            }
        }
        private void pckTransportMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModelAutoCompleteResult item = ((Picker)sender).SelectedItem as ModelAutoCompleteResult;
            if (item != null)
            {
                viewModel.TransportModeId = item.Value;
            }

        }

        private void pckServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModelAutoCompleteResult item = ((Picker)sender).SelectedItem as ModelAutoCompleteResult;
            if (item != null)
            {
                viewModel.ServiceTypeId = item.Value;
            }
        }
    }
}