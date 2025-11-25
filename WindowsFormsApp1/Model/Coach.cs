using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1.Model
{
    public class Coach
    {
        private string name;
        private int age;

        public Coach(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid name");
                }
                name = value;
            }
        }
        public int Age
        {
            get => age;
            set
            {
                if (value < 14)
                {
                    throw new ArgumentException("Coach must be 14 years old or older.");
                }
                age = value;
            }
        }

        public override string ToString()
        {
            return $"{Name}, Age: {Age}";
        }

    }
}
