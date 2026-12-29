using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Services
{
	public class ReportService
	{
		public List<TaskItem> GetOverdueTasks(List<TaskItem> tasks)
		{
			var result = new List<TaskItem>();
			foreach (var t in tasks)
				if (t.IsOverdue()) result.Add(t);
			return result;
		}

		public List<TaskItem> GetUpcomingTasks(List<TaskItem> tasks)
		{
			var result = new List<TaskItem>();
			foreach (var t in tasks)
				if (t.IsUpcoming()) result.Add(t);
			return result;
		}

		public void GenerateFullReport(List<TaskItem> tasks)
		{
			var sb = new StringBuilder();
			sb.AppendLine("========== TASK REPORT ==========");
			sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
			sb.AppendLine($"Total tasks: {tasks.Count}");
			sb.AppendLine();

			int toDo = 0, inProgress = 0, done = 0;
			foreach (var t in tasks)
			{
				if (t.Status == TaskStatus.ToDo) toDo++;
				else if (t.Status == TaskStatus.InProgress) inProgress++;
				else done++;
			}
			sb.AppendLine($"Status breakdown -> To-Do: {toDo} | In Progress: {inProgress} | Done: {done}");
			sb.AppendLine();

			var overdue = GetOverdueTasks(tasks);
			sb.AppendLine($"--- OVERDUE TASKS ({overdue.Count}) ---");
			if (overdue.Count == 0)
				sb.AppendLine("None.");
			else
				foreach (var t in overdue) sb.AppendLine("  " + t);

			sb.AppendLine();
			var upcoming = GetUpcomingTasks(tasks);
			sb.AppendLine($"--- UPCOMING TASKS (next 7 days) ({upcoming.Count}) ---");
			if (upcoming.Count == 0)
				sb.AppendLine("None.");
			else
				foreach (var t in upcoming) sb.AppendLine("  " + t);

			sb.AppendLine("=================================");

			string report = sb.ToString();
			Console.WriteLine(report);

			try
			{
				string reportPath = Path.Combine(AppContext.BaseDirectory, "report.txt");
				File.WriteAllText(reportPath, report);
				Console.WriteLine($"Report saved to: {reportPath}");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Could not save report: {ex.Message}");
			}
		}
	}
}