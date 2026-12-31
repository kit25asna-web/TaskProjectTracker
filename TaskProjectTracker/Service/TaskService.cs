using System;
using System.Collections.Generic;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;
using TaskStatus = TaskProjectTracker.Models.TaskStatus;

namespace TaskProjectTracker.Services
{
	public class TaskService : ITaskService
	{
		private readonly List<TaskItem> _tasks;
		private readonly IDataStorage _storage;

		public TaskService(IDataStorage storage)
		{
			_storage = storage;
			_tasks = _storage.LoadTasks();
		}

		public List<TaskItem> GetAllTasks() => _tasks;

		public TaskItem GetTaskById(string id)
		{
			foreach (var task in _tasks)
			{
				if (string.Equals(task.Id, id, StringComparison.OrdinalIgnoreCase))
					return task;
			}
			return null;
		}

		public bool IdExists(string id)
		{
			return GetTaskById(id) != null;
		}

		public bool AddTask(TaskItem task)
		{
			if (task == null) return false;
			if (IdExists(task.Id))
			{
				Console.WriteLine($"Error: Task ID '{task.Id}' already exists.");
				return false;
			}
			_tasks.Add(task);
			Logger.Instance.Log($"Task created: [{task.Id}] {task.Title} (Priority: {task.Priority}, Due: {task.DueDate:yyyy-MM-dd})");
			_storage.SaveTasks(_tasks);
			return true;
		}

		public bool UpdateStatus(string id, TaskStatus newStatus)
		{
			TaskItem task = GetTaskById(id);
			if (task == null)
			{
				Console.WriteLine($"Error: No task found with ID '{id}'.");
				return false;
			}

			TaskStatus oldStatus = task.Status;
			task.Status = newStatus;
			Logger.Instance.Log($"Status updated for [{id}]: {oldStatus} -> {newStatus}");
			_storage.SaveTasks(_tasks);
			return true;
		}
		public bool UpdateTask(TaskItem updatedTask)
		{
			if (updatedTask == null || string.IsNullOrWhiteSpace(updatedTask.Id))
				return false;

			TaskItem existingTask = GetTaskById(updatedTask.Id);

			if (existingTask == null)
				return false;

			if (string.IsNullOrWhiteSpace(updatedTask.Title))
				return false;

			existingTask.Title = updatedTask.Title;
			existingTask.Description = updatedTask.Description;
			existingTask.DueDate = updatedTask.DueDate;
			existingTask.Priority = updatedTask.Priority;
			existingTask.Assignee = updatedTask.Assignee;

			_storage.SaveTasks(_tasks);

			Console.WriteLine($"Task '{updatedTask.Id}' updated successfully.");
			return true;
		}
		public bool DeleteTask(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				return false;

			TaskItem task = GetTaskById(id);

			if (task == null)
				return false;

			_tasks.Remove(task);
			_storage.SaveTasks(_tasks);

			Console.WriteLine($"Task '{id}' deleted successfully.");
			return true;
		}

		public string GenerateNewId()
		{
			int maxNumber = 0;
			foreach (var task in _tasks)
			{
				if (task.Id != null && task.Id.StartsWith("T"))
				{
					if (int.TryParse(task.Id.Substring(1), out int number))
					{
						if (number > maxNumber) maxNumber = number;
					}
				}
			}
			return "T" + (maxNumber + 1).ToString("D3");
		}

		public void Save() => _storage.SaveTasks(_tasks);
	}
}