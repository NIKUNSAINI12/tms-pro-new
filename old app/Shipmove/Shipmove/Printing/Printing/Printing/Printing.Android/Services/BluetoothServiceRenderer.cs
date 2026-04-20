using Android.App;
using Android.Content;
using Android.Print;
using Android.PrintServices;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Printing.Droid;
using Printing.Services;
using System.IO;
using System.Threading.Tasks;
//using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;
using Application = Android.App.Application;
using Printing.Droid.Services;
using Android.Bluetooth;
using Android.Content.PM;
using System.Collections.Generic;
using System.Linq;
using System;
using Java.Util;
using Android.Graphics;
using System.Text;
using Xamarin.Forms;
using tsclib;
using System.Threading;
using Printing.Models;
using static Android.Graphics.ColorSpace;
using Android;
using System.Reflection;
using Android.Content.Res;

[assembly: Xamarin.Forms.Dependency(typeof(BluetoothServiceRenderer))]
namespace Printing.Droid.Services
{
    class BluetoothServiceRenderer : IPrintService
    {
        bluetooth bt = new bluetooth();
       

        private const int PrinterWidthDots = 384;
        public void Print(Stream inputStream, string fileName)
        {
            if (inputStream.CanSeek)
                //Reset the position of PDF document stream to be printed
                inputStream.Position = 0;
            string createdFilePath = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal), fileName);
            using (var dest = System.IO.File.OpenWrite(createdFilePath))
                inputStream.CopyTo(dest);
            string filePath = createdFilePath;
            var activity = Xamarin.Essentials.Platform.CurrentActivity;
            PrintManager printManager = (PrintManager)activity.GetSystemService(Context.PrintService);
            PrintDocumentAdapter pda = new CustomPrintDocumentAdapter(filePath);
            //Print with null PrintAttributes
            printManager.Print(fileName, pda, null);
        }
        public async Task CreatePdf(string fileName, string content)
        {
            // Create a new PDF document
            Document document = new Document();

            // Set the output file path
            string filePath = System.IO.Path.Combine(Android.OS.Environment.ExternalStorageDirectory.AbsolutePath, fileName);

            // Create a new FileStream to write the PDF file
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                // Create a PdfWriter to write to the FileStream
                PdfWriter writer = PdfWriter.GetInstance(document, stream);

                // Open the PDF document
                document.Open();

                // Add content to the PDF document
                document.Add(new Paragraph(content));

                // Close the PDF document
                document.Close();
            }

            // Send a broadcast to notify the file manager about the new file
            //Intent intent = new Intent(Intent.ActionMediaScannerScanFile);
            //intent.SetData(Android.Net.Uri.FromFile(new Java.IO.File(filePath)));
            //Application.Context.SendBroadcast(intent);

            // Load the PDF file for printing
            byte[] pdfData = File.ReadAllBytes(filePath);
            Stream pdfStream = new MemoryStream(pdfData);

            Print(pdfStream, "Out_" + fileName);
        }

        public IList<string> GetDeviceList()
        {

            using (BluetoothAdapter bluetoothAdapter = BluetoothAdapter.DefaultAdapter)
            {
                if (bluetoothAdapter == null)
                {
                    return null;
                }
                else
                {
                    var btdevice = bluetoothAdapter.BondedDevices?.Select(i => i.Name).ToList();
                    return btdevice;
                }

            }
        }
        public async Task BluetoothPrint(string deviceName, List<TripsheetDocketCarton> lst, int PaperSize, string CompanyName)
        {
            using (BluetoothAdapter bluetoothAdapter = BluetoothAdapter.DefaultAdapter)
            {
                BluetoothDevice device = (from bd in bluetoothAdapter?.BondedDevices
                                          where bd?.Name == deviceName
                                          select bd).FirstOrDefault();

                BluetoothSocket socket = null;

                try
                {
                    if (device != null)
                    {
                        string str = device.ToString();

                        bt.openport(str);
                        Thread.Sleep(500);

                        string status = bt.printerstatus();
                        int height = 0;

                        if (PaperSize == 1)
                        {
                            ////////////  For SIZE 60 mm,35 mm///////// 

                            bt.sendcommand("SIZE 60 mm,35 mm\r\n");
                            bt.sendcommand("GAP 0 mm,0 mm\r\n");
                            bt.sendcommand("DIRECTION 0\r\n");
                            bt.sendcommand("T {10}\r\n");
                            bt.setup(85, 35, 4, 15, 0, 3, 0);



                            foreach (var item in lst)
                            {
                                bt.clearbuffer();
                                bt.printerfont(20, 20, "3", 0, 1, 1, CompanyName);
                                bt.barcode(20, 60, "128", 100, 1, 0, 3, 2, item.BarCodeNoPrint);
                                bt.printerfont(20, 200, "3", 0, 1, 1, "Docket No. : "+ item.CNoteNo);
                                bt.printlabel(1, 1);
                            }
                            //////////// End  For SIZE 60 mm,35 mm ///////// 
                        }
                        else if (PaperSize == 2)
                        {
                            //////////// For SIZE 60 mm,60 mm ///////// 

                            bt.sendcommand("SIZE 60 mm,35 mm\r\n");
                            bt.sendcommand("GAP 0 mm,0 mm\r\n");
                            bt.sendcommand("DIRECTION 0\r\n");
                            bt.sendcommand("T {10}\r\n");
                            bt.setup(60, 60, 4, 15, 0, 3, 0);

                            
                            foreach (var item in lst)
                            {
                                height = 150;
                                bt.clearbuffer();
                                bt.printerfont(50, height, "3", 0, 1, 1, CompanyName);
                                height = height+ 30;
                                bt.printerfont(50, height, "3", 0, 1, 1, "C/N :"+ item.CNoteNo);
                                bt.printerfont(300, height, "3", 0, 1, 1, "Box :"+ item.TotalBox.ToString());
                                height = height+ 30;
                                bt.printerfont(50, height, "3", 0, 1, 1, "From :"+ item.FromCity);
                                height = height+ 30;
                                bt.printerfont(50, height, "3", 0, 1, 1, "To :"+ item.ToCity);
                                height = height+ 30;
                                bt.printerfont(50, height, "3", 0, 1, 1, "Ref :"+ item.RefNo);
                                height = height+ 30;
                                bt.barcode(100, height, "128", 100, 1, 0, 3, 2, item.BarCodeNoPrint);
                                bt.printlabel(1, 1);
                            }

                            //////////// End  For SIZE 60 mm,60 mm ///////// 
                        }
                        else if (PaperSize == 3)
                        {
                            bt.sendcommand("SIZE 60 mm,45 mm\r\n");
                            bt.sendcommand("GAP 0 mm,0 mm\r\n");
                            bt.sendcommand("DIRECTION 0\r\n");
                            bt.sendcommand("T {10}\r\n");
                            bt.setup(85, 45, 4, 15, 0, 3, 0);
                            foreach (var item in lst)
                            {
                                bt.clearbuffer();
                                bt.sendcommand("BOX 10,10,560,375,2 \r\n");
                                bt.sendcommand("DIAGONAL 10, 100, 560, 100, 2 \r\n");
                                bt.printerfont(40, 40, "3", 0, 1, 1, CompanyName);
                                height = 105;
                                bt.barcode(40, height, "128", 70, 2, 0, 3, 2, item.BarCodeNoPrint);
                                //  string sourceFilePath = "Resources/drawable/logo.png";
                                // bt.sendcommand("DOWNLOAD  F, \"" + sourceFilePath + "\" \r\n");
                                //var imageSource = ImageSource.FromFile("logo.png");
                                //  string sourceFilePath = "Indinet.BMP";
                                //   bt.sendcommand("PUTBMP 50, 150,\"Indinet.BMP\",1,80 \r\n");
                                bt.sendcommand("DIAGONAL 10, 215, 560, 215, 2 \r\n");
                                height = 220;
                                bt.printerfont(50, height, "3", 0, 1, 1, ""+ item.CNoteNo);
                                bt.printerfont(300, height, "3", 0, 1, 1, "Pkt. "+ item.RefNo.ToString());
                                height = height+ 25;
                                bt.sendcommand("DIAGONAL 10, 250, 560, 250, 2 \r\n");

                                height = height+ 10;
                                bt.printerfont(50, height, "2", 0, 1, 1, ""+ item.FromCity+" - " + item.ToCity);

                                height = height+ 30;
                                bt.sendcommand("DIAGONAL 10, 280, 560, 280, 2 \r\n");

                                height = height+ 10;
                                bt.printerfont(50, height, "2", 0, 1, 1, ""+ item.Consignor);

                                height = height+ 30;
                                bt.printerfont(50, height, "2", 0, 1, 1, ""+ item.Consignee);


                                bt.printlabel(1, 1);
                            }

                        }
                        else if (PaperSize == 4)
                        {
                            //bt.sendcommand("SIZE 85 mm,85 mm\r\n");
                            //bt.sendcommand("GAP 0 mm,0 mm\r\n");
                            //bt.sendcommand("DIRECTION 1\r\n");
                            //bt.sendcommand("T {10}\r\n");
                            //bt.setup(85, 85, 4, 15, 0, 3, 0);


                            //foreach (var item in lst)
                            //{
                            //    bt.clearbuffer();
                            //   // bt.printerfont(20, 20, "3", 0, 1, 1, CompanyName);
                            //    bt.barcode(40, 5, "128", 100, 2, 0, 3, 2, item.BarCodeNoPrint);
                            //    bt.printerfont(90, 170, "3", 0, 1, 1, item.FromCity);
                            //    bt.printerfont(90, 250, "3", 0, 1, 1, item.ToCity);
                            //    bt.printerfont(90, 350, "3", 0, 1, 1, item.TotalBox.ToString());
                            //    bt.printerfont(90, 450, "3", 0, 1, 1, item.CNoteNo);
                            //    bt.printlabel(1, 1);
                            //}

                            foreach (var item in lst)
                            {
                                bt.clearbuffer();
                                bt.sendcommand("SIZE 35 mm,35 mm\r\n");
                                bt.sendcommand("GAP 0 mm,0 mm\r\n");
                                bt.sendcommand("DIRECTION 1\r\n");
                                bt.sendcommand("T {10}\r\n");
                                bt.setup(75, 45, 4, 15, 0, 3, 0);
                                bt.sendcommand("BOX 5,70,550,345,2 \r\n");
                                //bt.sendcommand("PUTBMP 6,5,\"logo_1.BMP\"\r\n");
                                bt.barcode(100, 90, "128", 50, 2, 0, 2, 2, item.BarCodeNoPrint);
                                bt.sendcommand("DIAGONAL 5, 170, 550, 170, 2 \r\n");
                                height = 175;
                                bt.printerfont(35, height, "2", 0, 1, 1, "" + item.sno);
                               // bt.printerfont(300, height, "2", 0, 1, 1, "Pkt. " + item.sno + "/" + item.TotalBox);
                                height = height + 25;
                                bt.sendcommand("DIAGONAL 5, "+height.ToString()+ ", 550, "+height.ToString()+ ", 2 \r\n");
                                height = height + 20;
                                bt.printerfont(35, height, "2", 0, 1, 1, "" + item.FromCity + " To " + item.ToCity);
                                height = height + 25;
                                bt.sendcommand("DIAGONAL 5, "+height.ToString()+ ", 550, " + height.ToString()+ ", 2 \r\n");

                                height = height + 20;
                                bt.printerfont(35, height, "2", 0, 1, 1, "" + item.ConsignorName);

                                height = height + 35;
                               // bt.sendcommand("DIAGONAL 5, " + height.ToString() + ", 550, " + height.ToString() + ", 2 \r\n");

                               // height = height + 20;
                                bt.printerfont(35, height, "2", 0, 1, 1, "" + item.ConsigneeName);

                                bt.printlabel(1, 1);
                            }
                        }

                        
                        bt.closeport(2000);
                    }

                }
                catch (Exception exp)
                {
                    throw exp;
                }
                finally
                {
                    //if (socket != null)
                    //{
                    //    socket.Close(); // Close the socket after printing
                    //}
                }
            }
        }

    }
}