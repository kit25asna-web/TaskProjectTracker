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
		[Fact]
		public void UpdateTask_WithValidDetails_UpdatesSuccessfully()
		{
			var storage = new FakeStorage();
			var service = new TaskService(storage);

			var task = new TaskItem(
				"T001", "Old Title", "Old Description",
				DateTime.Today, Priority.Low, "Alex");

			service.AddTask(task);

			var updatedTask = new TaskItem(
				"T001", "New Title", "New Description",
				DateTime.Today.AddDays(5), Priority.High, "Sneha");

			bool result = service.UpdateTask(updatedTask);

			Assert.True(result);
			Assert.Equal("New Title", service.GetTaskById("T001").Title);
			Assert.Equal(Priority.High, service.GetTaskById("T001").Priority);
		}
		[Fact]
		public void DeleteTask_WithExistingId_DeletesSuccessfully()
		{
			var storage = new FakeStorage();
			var service = new TaskService(storage);

			var task = new TaskItem(
				"T001", "Test Task", "Description",
				DateTime.Today, Priority.High, "Alex");

			service.AddTask(task);

			bool result = service.DeleteTask("T001");

			Assert.True(result);
			Assert.Null(service.GetTaskById("T001"));
		}
		[Fact]
		public void SearchService_FindsByDescription_CaseInsensitive()
		{
			var tasks = new List<TaskItem>
	{
		new TaskItem(
			"T001", "Website", "Creating a portfolio website",
			DateTime.Today, Priority.High, "Alex")
	};

			var search = new SearchService();

			var results = search.SearchTasks(tasks, "PORTFOLIO");

			Assert.Single(results);
			Assert.Equal("T001", results[0].Id);
		}
		[Fact]
		public void SortService_SortsByDueDate_EarliestFirst()
		{
			var tasks = new List<TaskItem>
	{
		new TaskItem("T001", "Later", "d",
			DateTime.Today.AddDays(10), Priority.Low, "A"),

		new TaskItem("T002", "Earlier", "d",
			DateTime.Today.AddDays(2), Priority.High, "B"),

		new TaskItem("T003", "Middle", "d",
			DateTime.Today.AddDays(5), Priority.Medium, "C")
	};

			var sorter = new SortingService();

			var sorted = sorter.SortByDueDate(tasks);

			Assert.Equal("T002", sorted[0].Id);
			Assert.Equal("T003", sorted[1].Id);
			Assert.Equal("T001", sorted[2].Id);
		}
	}
}