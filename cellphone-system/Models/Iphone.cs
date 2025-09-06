using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cellphone_system.Models
{
    public class Iphone : Smartphone
    {
        public Iphone(string number, string model, string imei, int memory, string brand) : base(number, model, imei, memory, brand)
        {
        }
        public override void InstallApp(string app)
        {
            Console.WriteLine($"Installing {app} on Iphone ");
        }
    }
}
