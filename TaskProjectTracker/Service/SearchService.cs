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

			string term = searchTerm.Trim().ToLower();

			for (int i = 0; i < tasks.Count; i++)
			{
				TaskItem t = tasks[i];
				bool idMatch = t.Id != null && t.Id.ToLower().Contains(term);
				bool titleMatch = t.Title != null && t.Title.ToLower().Contains(term);
				bool assigneeMatch = t.Assignee != null && t.Assignee.ToLower().Contains(term);

				if (idMatch || titleMatch || assigneeMatch)
					results.Add(t);
			}
			return results;
		}
	}
}