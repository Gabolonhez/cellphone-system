using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cellphone_system.Models
{
    public abstract class Smartphone
    {
        public string Number { get; set; }

        public Smartphone(string number, string model, string imei, int memory, string brand)
        {
            Number = number;
            Model = model;
            IMEI = imei;
            Memory = memory;
            Brand = brand;
        }
        private string Model { get; set; }
        private string IMEI { get; set; }
        private int Memory { get; set; } 
        public string Brand { get; set; }


        protected List<string> InstalledApps = new List<string>();

        public void PowerOn()
        {
            Console.WriteLine("Powering on...");
        }

        public void PowerOff()
        {
            Console.WriteLine("Powering off...");
        }

        public void Call ()
        {
            Console.WriteLine("Calling...");
        }

        public void ReceiveCall()
        {
            Console.WriteLine("Receiving call...");
        }

        public void SendMessage()
        {
            Console.WriteLine("Sending message...");
        }
        public void ReceiveMessage()
        {
            Console.WriteLine("Receiving message...");
        }

        public abstract void InstallApp(string app);

    }
}
