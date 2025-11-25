using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WindowsFormsApp1.Model
{
    public class Client
    {
        private string name;
        private int age;
        public Client(string name, int age, Membership membership)
        {
            Name = name;
            Age = age;
            Membership = membership;
            Workouts = new BindingList<Workout>();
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
                if (value < 7)
                {
                    throw new ArgumentException("Client must be 7 years old or older.");
                }
                age = value;
            }
        }
        public Membership Membership { get; set; }
        public BindingList<Workout> Workouts { get; set; }

        public override string ToString()
        {
            if (Membership.Price != 0)
            {
                return $"{Name}, Age: {Age}, Membership: {Membership.Type} {Membership.Duration}";
            }
            else
            {
                return $"{Name}, Age: {Age}";
            }
        }

    }
}
