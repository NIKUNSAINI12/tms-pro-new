using Printing.Models;
using Printing.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.App.Assist.AssistStructure;

namespace Printing.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AutocompletePage : ContentPage
	{
        private AutocompleteViewModel viewModel;
        bool lstTab = false;
        public AutocompletePage ()
		{
			InitializeComponent ();
            viewModel = new AutocompleteViewModel();
            BindingContext = viewModel;
        }
        private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            await viewModel.GetAutocompleteCustomers(e.NewTextValue, Application.Current.Properties["CompanyId"].ToString());
            if(viewModel.Customers.Count > 0)
            {
                if(lstTab == false)
                {
                    SuggestionsListView.IsVisible = true;
                    SuggestionsListView.ItemsSource = viewModel.Customers;
                }
                lstTab = false;
            }
            else
            {
                SuggestionsListView.ItemsSource = null;
                SuggestionsListView.IsVisible = false;
            }
        }

        private void SuggestionsListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null)
                return;

            // Reset background color for previously selected item
            if (SuggestionsListView.SelectedItem != null && SuggestionsListView.SelectedItem is ModelAutoCompleteResult selectedItem)
            {
                selectedItem.BackgroundColor = Xamarin.Forms.Color.White; // Set to the default color
                lstTab = true;
                autocompleteSearchBar.Text = selectedItem.Description;
            }
            SuggestionsListView.IsVisible = false;
          
        }
    }
}