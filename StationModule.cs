using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal abstract class StationModule
    {
        private double _energyConsumption;
        public string Name {  get; init; }
        public bool IsRunning { get; set; }

        protected StationModule(string name, double energyConsumption)
        {
            Name = name;
            _energyConsumption = energyConsumption;
            IsRunning = false;
        }
        public abstract void PerformDiagnostics();

        public virtual void Start()
        {
            IsRunning = true;
        }
    }
}
