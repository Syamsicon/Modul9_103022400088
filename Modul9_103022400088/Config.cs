using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Modul9_103022400088
{
    internal class Config
    {
        public string lang { get; set; }
        public Transfer transfer { get; set; }

        public string[] methods { get; set; }
      
        public Confirmation confirmation { get; set; }


        private string filepath = "bank_transfer_config.json";

        public Config()
        {
            loadConfig();
        }

        public void loadConfig()
        {
            if (File.Exists(filepath))
            {
                string json = File.ReadAllText(filepath);
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                string lg = Console.ReadLine();
                if (lg == confirmation.en) lang = "en";
                else lang = "id";


                if (lang == "en")
                {
                    Console.WriteLine("Please insert the amount of money to transfer: ");
                    int number = Console.Read();

                    if (number >= transfer.threshold)
                    {
                        Console.WriteLine("Transfer fee: " + transfer.high_fee);
                    }
                    else
                    {
                        Console.WriteLine("Transfer fee: " + transfer.low_fee);
                    }

                    Console.WriteLine("Amount: " + number);

                    Console.WriteLine("Select transfer method: ");

                }
                else if (lang == "id")
                {
                    Console.WriteLine("Masukkan jumnlah uang yang akan di transfer: ");
                    int number = Console.Read();

                    if (number >= transfer.threshold)
                    {
                        Console.WriteLine("Biaya transfer: " + transfer.high_fee);
                    }
                    else
                    {
                        Console.WriteLine("Biaya transfer: " + transfer.low_fee);
                    }

                    Console.WriteLine("Total biaya: " + number);

                    Console.WriteLine("Pilih metode transfer: ");
                }

                

            }
            
        }

        
    }
}

