using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class Motorcycle : Vehicle
    {
        public string Type { get; set; } // unique field

        public override void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed}, Type: {Type}");
        }
    }

}
