using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Text.Json;

namespace Bible_Reading_Tracker
{
    internal class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            ApplicationConfiguration.Initialize();

            var config = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();

            var secretsPath = config["BibleData"];

            

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frmBibleTracker(secretsPath));
        }
    }
}