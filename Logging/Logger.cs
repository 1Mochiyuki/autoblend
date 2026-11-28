using System.Collections.ObjectModel;
using Avalonia.Threading;

namespace AutoBlend.Logging
{
    public static class Logger
    {
        public record LogEntry(DateTime Time, string Level, string Message);
        private static readonly ObservableCollection<LogEntry> _entries = [];
        public static ReadOnlyObservableCollection<LogEntry> Entries { get; } = new(_entries);
        private const int MaxEntries = 5000;

        public static void Info(string message) => Add("[INFO]", message);
        public static void Error(string message) => Add("[ERROR]", message);
        public static void Warn(string message) => Add("[WARN]", message);
        public static void Debug(string message) => Add("[DEBUG]", message);

        private static void Add(string level, string message)
        {

            Console.WriteLine($"{DateTime.Now:HH:mm:ss} {level}: {message}");

            void AddEntry()
            {
                _entries.Add(new LogEntry(DateTime.Now, level, message));
                if (_entries.Count > MaxEntries)
                {
                    _entries.RemoveAt(0);
                }
            }

            if (!Dispatcher.UIThread.CheckAccess())
            {
                Dispatcher.UIThread.Post(AddEntry);
                return;
            }

            AddEntry();

        }

    }
}
