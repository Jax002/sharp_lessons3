using sharp_lessons3;

// 1. Абстракція та Наслідування

var lifeSupport = new LifeSupportModule("модуль 1", 100);
var scienceModule = new ScienceModule("модуль 2", 150);

scienceModule.AddResearchProject("Изучение растений");
scienceModule.AddResearchProject("Измерения");

// 2. Поліморфізм
Console.WriteLine("Запуск модулей");
lifeSupport.Start();
scienceModule.Start();

lifeSupport.PerformDiagnostics();
scienceModule.PerformDiagnostics();

// 3. Інтерфейси
Console.WriteLine("Запуск интерфейсы");
NuclearReactor reactor = new NuclearReactor();
SolarPanel panel = new SolarPanel();

Console.WriteLine($"Реактор: {reactor.GetOutput()} МВт");
Console.WriteLine($"Сонячна панель: {panel.GetOutput():F2} МВт");

// 4. Дженеріки (Generics) та Обмеження
Console.WriteLine("Запуск Джейнерики");
var storage = new StorageUnit<Object>();
storage.AddItem("Предмет 1");
storage.AddItem("Предмет 2");
Console.WriteLine(storage.GetItem(0));

// 5. Using та IDisposable
Console.WriteLine("Логирование");

string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
string logPath = Path.Combine(projectPath, "log.txt");

Console.WriteLine($"Файл лога: {logPath}");

using (StationLog log = new StationLog(logPath))
{
    log.Write("Симуляция");
    log.Write("Все хорошо");
    Console.WriteLine("Лог записан");
}

Console.WriteLine("\nГотово!");