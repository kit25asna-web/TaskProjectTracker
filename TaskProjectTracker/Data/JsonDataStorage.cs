using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Data
{
	public class JsonDataStorage : IDataStorage
	{
		private readonly string _dataFilePath;

		public JsonDataStorage()
		{
			_dataFilePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
		}

		public void SaveTasks(List<TaskItem> tasks)
		{
			try
			{
				var options = new JsonSerializerOptions { WriteIndented = true };
				string json = JsonSerializer.Serialize(tasks, options);
				File.WriteAllText(_dataFilePath, json);
				Logger.Instance.Log($"Saved {tasks.Count} task(s) to JSON file.");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error saving tasks: {ex.Message}");
				Logger.Instance.Log($"ERROR saving tasks: {ex.Message}");
			}
		}

		public List<TaskItem> LoadTasks()
		{
			try
			{
				if (!File.Exists(_dataFilePath))
				{
					Logger.Instance.Log("No tasks.json file found. Starting fresh.");
					return new List<TaskItem>();
				}

				string json = File.ReadAllText(_dataFilePath);
				if (string.IsNullOrWhiteSpace(json))
					return new List<TaskItem>();

				var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
				return tasks ?? new List<TaskItem>();
			}
			catch (JsonException jex)
			{
				Console.WriteLine("Warning: tasks.json is malformed. Starting with empty list.");
				Logger.Instance.Log($"ERROR malformed JSON: {jex.Message}");
				return new List<TaskItem>();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Warning: Could not load tasks: {ex.Message}");
				Logger.Instance.Log($"ERROR loading tasks: {ex.Message}");
				return new List<TaskItem>();
			}
		}

		public string GetDataFilePath() => _dataFilePath;
	}
}