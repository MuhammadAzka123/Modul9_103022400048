using System;
using System.IO;
using System.Text.Json;

namespace Modul9_103022400048
{
    public class BankTransferConfig
    {
        private string lang { get { return lang; } }
        private string transfer { get { return lang; } }
        private string metohd { get { return lang; } }
        private string lang { get { return lang; } }

        private const string path = "bank_tranfer_config.json";

    }

    public BankTransferConfig()
        {
            LoadConfig();
        }

        private void LoadConfig() {
            string configPath = "bank_tranfer_config.json";

            if (!File.Exists(configPath))
            {
                Console.WriteLine("File konfigurasi tidak. Menggunakan nilai default.")
                    return;
            }
        }

}
