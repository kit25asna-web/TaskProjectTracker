using System;
using System.Collections.Generic;
using Xunit;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests
{
	public class FakeStorage : IDataStorage
	{
		public List<TaskItem> SavedTasks = new List<TaskItem>();
		public List<TaskItem> InitialTasks = new List<TaskItem>();

		public void SaveTasks(List<TaskItem> tasks) => SavedTasks = tasks;
		public List<TaskItem> LoadTasks() => new List<TaskItem>(InitialTasks);
	}

	public class TaskServiceTests
	{
		[Fact]
		public void AddTask_WithUniqueId_AddsSuccessfully()
		{
			var storage = new FakeStorage();
			var service = new TaskService(storage);
			var task = new TaskItem("T001", "Write docs", "desc",
									 DateTime.Today.AddDays(2), Priority.High, "Sneha");

			bool added = service.AddTask(task);

			Assert.True(added);
			Assert.Single(service.GetAllTasks());
		}

		[Fact]
		public void AddTask_WithDuplicateId_ReturnsFalse()
		{
			var storage = new FakeStorage();
			var service = new TaskService(storage);
			var t1 = new TaskItem("T001", "A", "d", DateTime.Today, Priority.Low, "X");
			var t2 = new TaskItem("T001", "B", "d", DateTime.Today, Priority.Low, "Y");

			service.AddTask(t1);
			bool addedSecond = service.AddTask(t2);

			Assert.False(addedSecond);
			Assert.Single(service.GetAllTasks());
		}

		[Fact]
		public void UpdateStatus_ChangesTaskStatus()
		{
			var storage = new FakeStorage();
			var service = new TaskService(storage);
			var task = new TaskItem("T001", "Test", "d", DateTime.Today, Priority.Medium, "Sneha");
			service.AddTask(task);

			bool updated = service.UpdateStatus("T001", TaskStatus.Done);

			Assert.True(updated);
			Assert.Equal(TaskStatus.Done, service.GetTaskById("T001").Status);
		}

		[Fact]
		public void SearchService_FindsByAssignee_CaseInsensitive()
		{
			var tasks = new List<TaskItem>
			{
				new TaskItem("T001", "Alpha", "d", DateTime.Today, Priority.Low, "Sneha"),
				new TaskItem("T002", "Beta",  "d", DateTime.Today, Priority.Low, "Amit")
			};
			var search = new SearchService();

			var results = search.SearchTasks(tasks, "SNEHA");

			Assert.Single(results);
			Assert.Equal("T001", results[0].Id);
		}

		[Fact]
		public void SortService_SortsByPriority_HighFirst()
		{
			var tasks = new List<TaskItem>
			{
				new TaskItem("T001", "Low",    "d", DateTime.Today, Priority.Low,    "A"),
				new TaskItem("T002", "High",   "d", DateTime.Today, Priority.High,   "B"),
				new TaskItem("T003", "Medium", "d", DateTime.Today, Priority.Medium, "C")
			};
			var sorter = new SortingService();

			var sorted = sorter.SortByPriority(tasks);

			Assert.Equal(Priority.High, sorted[0].Priority);
			Assert.Equal(Priority.Medium, sorted[1].Priority);
			Assert.Equal(Priority.Low, sorted[2].Priority);
		}

		[Fact]
		public void TaskItem_IsOverdue_TrueForPastUndoneTask()
		{
			var task = new TaskItem("T001", "Old", "d",
									DateTime.Today.AddDays(-3), Priority.High, "X");
			Assert.True(task.IsOverdue());
		}

		[Fact]
		public void TaskItem_IsUpcoming_TrueWithinSevenDays()
		{
			var task = new TaskItem("T001", "Soon", "d",
									DateTime.Today.AddDays(3), Priority.Medium, "X");
			Assert.True(task.IsUpcoming());
		}
	}
}