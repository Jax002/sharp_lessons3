using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal interface IEnergySource
    {
        public double GetOutput();
        public string EnergyType { get; }
    }
}
