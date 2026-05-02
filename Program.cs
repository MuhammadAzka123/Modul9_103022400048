using System;
using Modul9_103022400048;

public class program
{
    public static void Main(string[] args)
    {
        BankTransferConfig bankTransferConfig = new BankTransferConfig();
        bankTransferConfig.ReadConfigFile();

        if (bankTransferConfig.config.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to transfer: ");
        }
        else
        {
            Console.WriteLine("Masukkan jumlah uang yang akan di transfer: ");
        }

        string input = Console.ReadLine();

        if (bankTransferConfig.config.lang == "en")
        {
            Console.WriteLine("Transfer Fee = ");
            Console.WriteLine("Amount = ");
            Console.WriteLine("“Select transfer method: ");
        }
        else
        {
            Console.WriteLine("Biaya Transfer = ");
            Console.WriteLine("Total Biaya = ");
            Console.WriteLine("Pilih metode transfer: ");
        }
    }
}
