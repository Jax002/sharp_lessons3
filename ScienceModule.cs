using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    internal class ScienceModule : StationModule
    {
        public List<string> ResearchProjects { get; } = new List<string>();
        public ScienceModule(string name, double energyConsumption) : base(name, energyConsumption)
        {
        }

        public override void PerformDiagnostics()
        {

            if (ResearchProjects.Count > 0)
            {
                Console.WriteLine("Проекты:");
                foreach (var project in ResearchProjects)
                {
                    Console.WriteLine($"  - {project}");
                }
            }
            else
            {
                Console.WriteLine("Нет проектов");
            }
        }

        public void AddResearchProject(string project)
        {
            ResearchProjects.Add(project);
        }

        public override void Start()
        {
            base.Start(); 
            Console.WriteLine($"Подготовка микроскопа: {Name}");

        }
    }
}
