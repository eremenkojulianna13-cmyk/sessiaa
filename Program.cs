using System;
using System.Windows.Forms;

namespace StoreApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // для .NET 8+
            Application.Run(new MainForm());
        }
    }
}
