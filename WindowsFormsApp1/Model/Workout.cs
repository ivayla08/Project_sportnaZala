using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Model
{
    public class Workout
    {
        private string name;
        private int durationInMinutes;
        public Workout(string name, int durationInMinutes, DateTime startHour, Coach coach)
        {
            Name = name;
            DurationInMinutes = durationInMinutes;
            StartHour = startHour;
            Coach = coach;
        }

        public string Name 
        { 
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Workout name cannot be empty");
                }
                name = value;
            }
        }
        public int DurationInMinutes 
        {
            get => durationInMinutes;
            set
            {
                if (value > 120)
                {
                    throw new ArgumentException("Invalid workout duration");
                }
                durationInMinutes = value;
            }
        }
        public DateTime StartHour { get; set; }
        public Coach Coach { get; set; }

        public override string ToString()
        {
            return $"{Name} - {DurationInMinutes} minutes starting at {StartHour:HH:mm} with coach: {Coach.Name}";
        }
    }
}
