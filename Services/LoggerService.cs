namespace UniversityApi.Services
{
    public class LoggerService : ILoggerService
    {
        private static LoggerService? _instance;
        private static readonly object _lock = new();

        private LoggerService() { }

        public static LoggerService Instance
        {
            get
            {
                lock (_lock)
                {
                    _instance ??= new LoggerService();
                    return _instance;
                }
            }
        }

        public void Log(string message)
        {
            var logMessage = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}";
            Console.WriteLine(logMessage);

            File.AppendAllText("apilogs.txt", logMessage + Environment.NewLine);
        }
    }
}
