
using System;
using System.Collections.Generic;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Services
{
	public class SearchService
	{
		public List<TaskItem> SearchTasks(List<TaskItem> tasks, string searchTerm)
		{
			var results = new List<TaskItem>();

			if (tasks == null || string.IsNullOrWhiteSpace(searchTerm))
				return results;

			string term = searchTerm.Trim();

			foreach (TaskItem task in tasks)
			{
				if (task == null)
					continue;

				bool idMatch = task.Id != null &&
					task.Id.Contains(term, StringComparison.OrdinalIgnoreCase);

				bool titleMatch = task.Title != null &&
					task.Title.Contains(term, StringComparison.OrdinalIgnoreCase);

				bool assigneeMatch = task.Assignee != null &&
					task.Assignee.Contains(term, StringComparison.OrdinalIgnoreCase);

				bool descriptionMatch = task.Description != null &&
					task.Description.Contains(term, StringComparison.OrdinalIgnoreCase);

				if (idMatch || titleMatch || assigneeMatch || descriptionMatch)
					results.Add(task);
			}

			return results;
		}
	}
}
