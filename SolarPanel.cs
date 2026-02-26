using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal class SolarPanel : IEnergySource
    {
        public string EnergyType => "Солнечная энергия";
        private double _sunIntensity;

        public double GetOutput()
        {
            _sunIntensity = new Random().NextDouble()*100;
            return  _sunIntensity;
        }
    }
}
