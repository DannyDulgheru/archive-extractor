using System;
using System.Windows.Forms;

namespace ZipExtractor
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            
            // Get the archive file path from command line arguments
            string archiveFilePath = args.Length > 0 ? args[0] : null;
            
            Application.Run(new ModernMainForm(archiveFilePath));
        }
    }
}