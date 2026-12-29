using System.Collections.Generic;
using TaskProjectTracker.Models;
using TaskStatus = TaskProjectTracker.Models.TaskStatus;

namespace TaskProjectTracker.Interfaces
{
	public interface ITaskService
	{
		List<TaskItem> GetAllTasks();
		TaskItem GetTaskById(string id);
		bool AddTask(TaskItem task);
		bool UpdateStatus(string id, TaskStatus newStatus);
		bool IdExists(string id);
	}
}