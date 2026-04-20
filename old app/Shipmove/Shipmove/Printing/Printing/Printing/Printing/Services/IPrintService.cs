using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Printing.Models;

namespace Printing.Services
{
    public interface IPrintService
    {

        void Print(Stream inputStream, string fileName);
        Task CreatePdf(string fileName, string content);
        IList<string> GetDeviceList();
        Task BluetoothPrint(string deviceName, List<TripsheetDocketCarton> lst, 
            int PaperSize, string CompanyName);

    }
}
