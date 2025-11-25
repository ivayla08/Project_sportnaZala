using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Model
{
    public class Club
    {
        public Club()
        {
            Clients = new BindingList<Client>();
            Workouts = new BindingList<Workout>();
            Coaches = new BindingList<Coach>();
        }

        public BindingList<Client> Clients { get; set; }
        public BindingList<Workout> Workouts { get; set; }
        public BindingList<Coach> Coaches { get; set; }
    }
}
