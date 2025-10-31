using System;
using System.Windows.Forms;
using Projekat2.Data;

namespace Projekat2
{
    internal static class Program
    {
        /// <summary>
        ///  Glavna ulazna ta?ka aplikacije.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // Za prilago?avanje konfiguracije aplikacije kao što su visoke DPI postavke ili default font,
            // pogledajte https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            Application.Run(new Form1());
        }
    }
}