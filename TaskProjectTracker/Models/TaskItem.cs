using System;

namespace TaskProjectTracker.Models
{
	public class TaskItem
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public DateTime DueDate { get; set; }
		public Priority Priority { get; set; }
		public string Assignee { get; set; }
		public TaskStatus Status { get; set; }

		public TaskItem() { }

		public TaskItem(string id, string title, string description,
						DateTime dueDate, Priority priority, string assignee)
		{
			Id = id;
			Title = title;
			Description = description;
			DueDate = dueDate;
			Priority = priority;
			Assignee = assignee;
			Status = TaskStatus.ToDo;
		}

		public bool IsOverdue()
		{
			return Status != TaskStatus.Done && DueDate.Date < DateTime.Today;
		}

		public bool IsUpcoming()
		{
			DateTime today = DateTime.Today;
			return Status != TaskStatus.Done
				   && DueDate.Date >= today
				   && DueDate.Date <= today.AddDays(7);
		}

		public override string ToString()
		{
			return $"[{Id}] {Title} | Priority: {Priority} | Due: {DueDate:yyyy-MM-dd} | " +
				   $"Status: {Status} | Assignee: {Assignee}";
		}
	}
}