using Printing.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace Printing.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}