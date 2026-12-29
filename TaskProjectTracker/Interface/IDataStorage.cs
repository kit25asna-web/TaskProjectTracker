using System.Collections.Generic;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Interfaces
{
	public interface IDataStorage
	{
		void SaveTasks(List<TaskItem> tasks);
		List<TaskItem> LoadTasks();
	}
}