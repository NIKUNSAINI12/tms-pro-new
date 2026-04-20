using Printing.Services;
using Printing.Views;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Printing
{
    public partial class App : Application
    {
        static string photoPath = "";
        public App()
        {
            InitializeComponent();
            DependencyService.Register<MockDataStore>();
            MainPage = new AppShell();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
