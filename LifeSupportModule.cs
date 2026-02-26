using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal class LifeSupportModule : StationModule
    {

        private double _oxygenState;
        public LifeSupportModule(string name, double energyConsumption) : base(name, energyConsumption)
        {
                _oxygenState = 100.0; 
        }

        public override void PerformDiagnostics()
        {
            Console.WriteLine($" Проверем состояние кислорода {Name} ");
            Console.WriteLine($"Состояние {_oxygenState:F1}%");
        }
    }
}
