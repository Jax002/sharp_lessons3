using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    public class StationLog : IDisposable
    {
        private StreamWriter _writer;
        private bool _disposed = false;


        public StationLog(string filePath)
        {
            _writer = new StreamWriter(filePath, append: true);
            _writer.AutoFlush = false; 
        }

        public void Write(string message)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(StationLog));
            _writer.WriteLine(message);
            Console.WriteLine($"Лог: {message}"); 
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _writer?.Dispose(); 
                _disposed = true;
                Console.WriteLine("Конец. Лог сохранён");
            }
        }
    }
}
