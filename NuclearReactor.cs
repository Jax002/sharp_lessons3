using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal class NuclearReactor : IEnergySource
    {
        private const double STABLE_POWER = 150.0;
        public string EnergyType => "Ядерная энергия";

        public double GetOutput()
        {
            return STABLE_POWER;
        }
    }
}
