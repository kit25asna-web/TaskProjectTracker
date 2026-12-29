using System;
using System.IO;

namespace TaskProjectTracker.Utilities
{
	public class Logger
	{
		private static Logger _instance;
		private static readonly object _lock = new object();
		private readonly string _logFilePath;

		private Logger()
		{
			_logFilePath = Path.Combine(AppContext.BaseDirectory, "activity_log.txt");
		}

		public static Logger Instance
		{
			get
			{
				lock (_lock)
				{
					if (_instance == null)
						_instance = new Logger();
					return _instance;
				}
			}
		}

		public void Log(string message)
		{
			try
			{
				string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
				File.AppendAllText(_logFilePath, line + Environment.NewLine);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Warning: Could not write to log file: {ex.Message}");
			}
		}

		public string[] ReadLogs()
		{
			try
			{
				if (!File.Exists(_logFilePath))
					return new string[0];
				return File.ReadAllLines(_logFilePath);
			}
			catch
			{
				return new string[0];
			}
		}

		public string GetLogFilePath() => _logFilePath;
	}
}