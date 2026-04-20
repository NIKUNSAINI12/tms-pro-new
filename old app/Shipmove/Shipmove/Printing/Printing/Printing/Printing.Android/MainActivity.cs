using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
using Android;

namespace Printing.Droid
{
    [Activity(Label = "Shipmove", Icon = "@mipmap/ic_launcher", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize )]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        const int RequestBluetoothPermissionId = 0;

        string[] RequiredPermissions =
        {
            Manifest.Permission.Bluetooth,
            Manifest.Permission.BluetoothAdmin,
            Manifest.Permission.BluetoothScan,
            Manifest.Permission.BluetoothConnect
        };

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);

            LoadApplication(new App());
        }
        protected override void OnStart()
        {
            base.OnStart();

            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.M)
            {
                // Check if the necessary permissions are granted
                if (CheckSelfPermission(Manifest.Permission.Bluetooth) != Android.Content.PM.Permission.Granted ||
                    CheckSelfPermission(Manifest.Permission.BluetoothAdmin) != Android.Content.PM.Permission.Granted ||
                    CheckSelfPermission(Manifest.Permission.BluetoothScan) != Android.Content.PM.Permission.Granted  ||
                    CheckSelfPermission(Manifest.Permission.BluetoothConnect) != Android.Content.PM.Permission.Granted)
                {
                    // Request the permissions
                    RequestPermissions(RequiredPermissions, RequestBluetoothPermissionId);
                }
            }

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            if (requestCode == RequestBluetoothPermissionId)
            {
                // Check if the permission was granted
                if (grantResults.Length == RequiredPermissions.Length &&
                    grantResults[0] == Android.Content.PM.Permission.Granted &&
                    grantResults[1] == Android.Content.PM.Permission.Granted &&
                    grantResults[2] == Android.Content.PM.Permission.Granted &&
                    grantResults[3] == Android.Content.PM.Permission.Granted)
                {
                    // Permission granted, you can proceed with Bluetooth functionality
                }
                else
                {
                    // Permission denied, handle accordingly
                }
            }


            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);


        }
    }
}