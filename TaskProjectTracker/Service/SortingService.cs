
using System.Collections.Generic;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Services
{
	public class SortingService
	{
		public List<TaskItem> SortByPriority(List<TaskItem> tasks)
		{
			var list = tasks == null
				? new List<TaskItem>()
				: new List<TaskItem>(tasks);

			int n = list.Count;

			for (int i = 0; i < n - 1; i++)
			{
				for (int j = 0; j < n - 1 - i; j++)
				{
					if ((int)list[j].Priority < (int)list[j + 1].Priority)
					{
						TaskItem temp = list[j];
						list[j] = list[j + 1];
						list[j + 1] = temp;
					}
				}
			}

			return list;
		}

		public List<TaskItem> SortByDueDate(List<TaskItem> tasks)
		{
			var list = tasks == null
				? new List<TaskItem>()
				: new List<TaskItem>(tasks);

			int n = list.Count;

			for (int i = 0; i < n - 1; i++)
			{
				for (int j = 0; j < n - 1 - i; j++)
				{
					if (list[j].DueDate > list[j + 1].DueDate)
					{
						TaskItem temp = list[j];
						list[j] = list[j + 1];
						list[j + 1] = temp;
					}
				}
			}

			return list;
		}
	}
}
