/*
 * Your Name
 * CST - 250
 * 01/01/2025
 * File I/O and LINQ
 * Activity 6
 */

using FileIOAndLINQ.PresentationLayer;

namespace FileIOAndLINQ
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmVerseList());
        }
    }
}
