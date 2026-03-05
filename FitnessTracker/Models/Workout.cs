using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker.Models
{
    internal abstract class Workout
    {
        //Properties
        //Protected means that only the same and any child classes can change that thing.
        public string Name { get; protected set; }
        //Private means it can only be modified by the same class.
        public DateTime Date { get; private set; } = DateTime.Now;

        public double DurationMins { get; private set; }

        //? allows the value to be null.
        public string? Notes { get; protected set; }

        //Constructor
        public Workout(string name, double duration, string? notes = null)
        {
            //Can validate the inputs straight from the constructor
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Workout name is required!");
            }
            if (duration <= 0)
            {
                throw new ArgumentException("Duration must be positive!");
            }
            //Once the inputs are validated set the data into the properties
            Name = name;
            DurationMins = duration;
            Notes = notes;
        }
    }
}
