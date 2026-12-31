using System;
using TaskProjectTracker.Data;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;
using TaskStatus = TaskProjectTracker.Models.TaskStatus;

namespace TaskProjectTracker
{
	class Program
	{
		static void Main(string[] args)
		{
			IDataStorage storage = new JsonDataStorage();
			ITaskService taskService = new TaskService(storage);

			var search = new SearchService();
			var sorter = new SortingService();
			var report = new ReportService();

			bool running = true;
			while (running)
			{
				ShowMenu();
				int choice = InputValidator.ReadMenuChoice(1, 13);
				Console.WriteLine();


				switch (choice)
				{
					case 1: HandleAddTask(taskService); break;
					case 2: HandleViewAll(taskService); break;
					case 3: HandleSearch(taskService, search); break;
					case 4: HandleUpdateStatus(taskService); break;
					case 5: HandleSort(taskService, sorter); break;
					case 6: HandleOverdue(taskService, report); break;
					case 7: HandleUpcoming(taskService, report); break;
					case 8: report.GenerateFullReport(taskService.GetAllTasks()); break;
					case 9: HandleViewLogs(); break;

					case 10:
						((TaskService)taskService).Save();
						Console.WriteLine("Data saved successfully.");
						break;

					case 11:
						((TaskService)taskService).Save();
						Logger.Instance.Log("Application exited.");
						running = false;
						Console.WriteLine("Goodbye!");
						break;

					case 12:
						HandleEditTask(taskService);
						break;

					case 13:
						HandleDeleteTask(taskService);
						break;
				}

			}
			Console.WriteLine();
			}
		

		static void ShowMenu()
		{
			Console.WriteLine("========== TASK & PROJECT TRACKER ==========");
			Console.WriteLine("1.  Add New Task");
			Console.WriteLine("2.  View All Tasks");
			Console.WriteLine("3.  Search Task");
			Console.WriteLine("4.  Update Task Status");
			Console.WriteLine("5.  Sort Tasks");
			Console.WriteLine("6.  View Overdue Tasks");
			Console.WriteLine("7.  View Upcoming Tasks");
			Console.WriteLine("8.  Generate Task Report");
			Console.WriteLine("9.  View Activity Logs");
			Console.WriteLine("10. Save Data");
			Console.WriteLine("11. Exit");
			Console.WriteLine("============================================");
		}
		static void HandleEditTask(ITaskService service)
		{
			Console.WriteLine("--- EDIT TASK ---");

			string id = InputValidator.ReadNonEmptyString("Enter task ID: ");
			var task = service.GetTaskById(id);

			if (task == null)
			{
				Console.WriteLine("Task not found.");
				return;
			}

			Console.WriteLine($"Current task: {task}");

			string title = InputValidator.ReadNonEmptyString("New title: ");
			string description = InputValidator.ReadNonEmptyString("New description: ");
			DateTime dueDate = InputValidator.ReadDate("New due date");
			Priority priority = InputValidator.ReadPriority();
			string assignee = InputValidator.ReadNonEmptyString("New assignee: ");

			var updatedTask = new TaskItem(
				task.Id, title, description, dueDate, priority, assignee);

			updatedTask.Status = task.Status;

			if (service.UpdateTask(updatedTask))
				Console.WriteLine("Task updated successfully.");
			else
				Console.WriteLine("Failed to update task.");
		}
		static void HandleDeleteTask(ITaskService service)
		{
			Console.WriteLine("--- DELETE TASK ---");

			string id = InputValidator.ReadNonEmptyString("Enter task ID: ");

			var task = service.GetTaskById(id);

			if (task == null)
			{
				Console.WriteLine("Task not found.");
				return;
			}

			Console.WriteLine($"Selected task: {task}");
			Console.Write("Are you sure? (Y/N): ");

			string confirmation = Console.ReadLine();

			if (confirmation?.Trim().ToUpper() == "Y")
			{
				if (service.DeleteTask(id))
					Console.WriteLine("Task deleted successfully.");
				else
					Console.WriteLine("Failed to delete task.");
			}
			else
			{
				Console.WriteLine("Deletion cancelled.");
			}
		}

		static void HandleAddTask(ITaskService service)
		{
			Console.WriteLine("--- ADD NEW TASK ---");
			var ts = (TaskService)service;

			string id;
			while (true)
			{
				Console.Write($"Suggested ID ({ts.GenerateNewId()}) - press Enter to accept, or type your own: ");
				string entered = Console.ReadLine();
				if (string.IsNullOrWhiteSpace(entered))
				{
					id = ts.GenerateNewId();
					break;
				}
				if (ts.IdExists(entered.Trim()))
				{
					Console.WriteLine("That ID already exists. Try again.");
					continue;
				}
				id = entered.Trim();
				break;
			}

			string title = InputValidator.ReadNonEmptyString("Title: ");
			string description = InputValidator.ReadNonEmptyString("Description: ");
			DateTime due = InputValidator.ReadDate("Due date");
			Priority priority = InputValidator.ReadPriority();
			string assignee = InputValidator.ReadNonEmptyString("Assignee: ");

			var task = new TaskItem(id, title, description, due, priority, assignee);
			if (ts.AddTask(task))
				Console.WriteLine($"Task '{id}' created successfully.");
		}

		static void HandleViewAll(ITaskService service)
		{
			var tasks = service.GetAllTasks();
			if (tasks.Count == 0)
			{
				Console.WriteLine("No tasks have been added yet.");
				return;
			}
			Console.WriteLine($"--- ALL TASKS ({tasks.Count}) ---");
			foreach (var t in tasks)
				Console.WriteLine(t);
		}

		static void HandleSearch(ITaskService service, SearchService search)
		{
			string term = InputValidator.ReadNonEmptyString("Search term (ID, title or assignee): ");
			var results = search.SearchTasks(service.GetAllTasks(), term);
			if (results.Count == 0)
			{
				Console.WriteLine("No matching tasks found.");
				return;
			}
			Console.WriteLine($"--- {results.Count} MATCH(ES) ---");
			foreach (var t in results) Console.WriteLine(t);
		}

		static void HandleUpdateStatus(ITaskService service)
		{
			string id = InputValidator.ReadNonEmptyString("Enter task ID to update: ");
			var task = service.GetTaskById(id);
			if (task == null)
			{
				Console.WriteLine($"No task found with ID '{id}'.");
				return;
			}
			Console.WriteLine($"Current task: {task}");
			TaskStatus newStatus = InputValidator.ReadStatus();
			if (service.UpdateStatus(id, newStatus))
				Console.WriteLine("Status updated successfully.");
		}

		static void HandleSort(ITaskService service, SortingService sorter)
		{
			if (service.GetAllTasks().Count == 0)
			{
				Console.WriteLine("No tasks to sort.");
				return;
			}
			Console.WriteLine("Sort by: 1) Priority (High first)  2) Due date (earliest first)");
			int choice = InputValidator.ReadMenuChoice(1, 2);
			var sorted = choice == 1
				? sorter.SortByPriority(service.GetAllTasks())
				: sorter.SortByDueDate(service.GetAllTasks());

			Console.WriteLine("--- SORTED TASKS ---");
			foreach (var t in sorted) Console.WriteLine(t);
		}

		static void HandleOverdue(ITaskService service, ReportService report)
		{
			var overdue = report.GetOverdueTasks(service.GetAllTasks());
			if (overdue.Count == 0)
			{
				Console.WriteLine("No overdue tasks. Well done!");
				return;
			}
			Console.WriteLine($"--- OVERDUE TASKS ({overdue.Count}) ---");
			foreach (var t in overdue) Console.WriteLine(t);
		}

		static void HandleUpcoming(ITaskService service, ReportService report)
		{
			var upcoming = report.GetUpcomingTasks(service.GetAllTasks());
			if (upcoming.Count == 0)
			{
				Console.WriteLine("No upcoming tasks in the next 7 days.");
				return;
			}
			Console.WriteLine($"--- UPCOMING TASKS (next 7 days) ({upcoming.Count}) ---");
			foreach (var t in upcoming) Console.WriteLine(t);
		}

		static void HandleViewLogs()
		{
			string[] logs = Logger.Instance.ReadLogs();
			if (logs.Length == 0)
			{
				Console.WriteLine("No activity logs recorded yet.");
				return;
			}
			Console.WriteLine($"--- ACTIVITY LOGS ({logs.Length} lines) ---");
			int start = Math.Max(0, logs.Length - 30);
			for (int i = start; i < logs.Length; i++)
				Console.WriteLine(logs[i]);
		}
	}
}