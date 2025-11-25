using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.Model;

namespace WindowsFormsApp1.Controller
{
    public class ClubController
    {
        public Club Club;

        public ClubController()
        {
            Club = new Club();
        }

        public string AddWorkout(Workout workout)
        {
            DateTime start1;
            DateTime start2;
            DateTime end1;
            DateTime end2;
            foreach (var item in Club.Workouts)
            {
                start1 = item.StartHour;
                int dur1 = item.DurationInMinutes;
                end1 = start1.AddMinutes(dur1);
                start2 = workout.StartHour;
                int dur2 = workout.DurationInMinutes;
                end2 = start2.AddMinutes(dur2);
                if (start1 < end2 && start2 < end1)
                {                   
                    return "This workout overlaps with an existing workout!";
                }
            }
            Club.Workouts.Add(workout);
            return "Workout added";
        }

        public string AddClient(Client client)
        {
            if (Club.Clients.Contains(client))
            {
                return $"This client already exists!";
            }

            Club.Clients.Add(client);
            return "Client added";
        }
        public string AddCoach(Coach coach)
        {
            if (Club.Coaches.Contains(coach))
            {
                return $"This coach already exists!";
            }

            Club.Coaches.Add(coach);
            return "Coach added";
        }

        public string RemoveWorkout(Workout workout)
        {
            var w = Club.Workouts.FirstOrDefault(x => x == workout);
            if (w == null)
            {
                return "No workouts with this name!";
            }

            Club.Workouts.Remove(w);
            return "Workout removed";
        }

        public string RemoveClient(Client client)
        {
            var c = Club.Clients.FirstOrDefault(x => x == client);
            if (c == null)
            {
                return "No client with this name!";
            }

            Club.Clients.Remove(c);
            return "Client removed";
        }

        public string RemoveCoach(Coach coach)
        {
            var c = Club.Coaches.FirstOrDefault(x => x == coach);
            if (c == null)
            {
                return "No coach with this name!";
            }

            Club.Coaches.Remove(c);
            return "Coach removed";
        }

        public List<string> ClientsInfo()
        {
            if (Club.Clients.Count == 0)
            {
                return new List<string> { "No clients in the club!" };
            }
            return Club.Clients.Select(x=>x.ToString()).ToList();
        }
        public List<string> CoachInfo()
        {
            if (Club.Coaches.Count == 0)
            {
                  return new List<string> { "No coaches" };
            }
            return Club.Coaches.Select(x=>x.ToString()).ToList();
        }

        public List<string> WorkoutsInfo()
        {
            if (Club.Workouts.Count == 0)
            {
                return new List<string> { "No workouts in the club" };
            }
            return Club.Workouts.Select(x=>x.ToString()).ToList();
        }

        public string AddWorkoutToClient(string workoutName, string clientName)
        {
            var w = Club.Workouts.FirstOrDefault(x => x.Name == workoutName);
            var c = Club.Clients.FirstOrDefault(x => x.Name == clientName);
            var cw = c.Workouts.FirstOrDefault(x => x.StartHour == w.StartHour);

            if (cw != null)
            {
                return $"{clientName} already has a workout at this time.";
            }

            c.Workouts.Add(w);
            return $"Workout added to {clientName}";
        }

        public string ShowClientWorkouts(string clientName)
        {
            var c = Club.Clients.FirstOrDefault(x => x.Name == clientName);

            return c.Workouts.ToString();
        }
    }
}
