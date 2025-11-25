using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Model
{
    public class Membership
    {
        public Membership(string type, double price, string duration)
        {
            Type = type;
            Price = price;
            Duration = duration;
        }

        public string Type { get; set; }
        public double Price { get; set; }
        public string Duration { get; set; }

        public override string ToString()
        {
            return $"{Type} Membership - {Duration} at ${Price}";
        }
    }
}
