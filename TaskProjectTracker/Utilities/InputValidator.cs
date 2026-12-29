using System;
using TaskProjectTracker.Models;
using TaskStatus = TaskProjectTracker.Models.TaskStatus;

namespace TaskProjectTracker.Utilities
{
	public static class InputValidator
	{
		public static string ReadNonEmptyString(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				string input = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(input))
					return input.Trim();
				Console.WriteLine("Input cannot be empty. Please try again.");
			}
		}

		public static DateTime ReadDate(string prompt)
		{
			while (true)
			{
				Console.Write(prompt + " (yyyy-MM-dd): ");
				string input = Console.ReadLine();
				if (DateTime.TryParse(input, out DateTime date))
					return date.Date;
				Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
			}
		}

		public static Priority ReadPriority()
		{
			while (true)
			{
				Console.WriteLine("Select priority: 1) Low  2) Medium  3) High");
				Console.Write("Choice: ");
				string input = Console.ReadLine();
				switch (input)
				{
					case "1": return Priority.Low;
					case "2": return Priority.Medium;
					case "3": return Priority.High;
					default:
						Console.WriteLine("Invalid choice. Enter 1, 2 or 3.");
						break;
				}
			}
		}

		public static TaskStatus ReadStatus()
		{
			while (true)
			{
				Console.WriteLine("Select status: 1) To-Do  2) In Progress  3) Done");
				Console.Write("Choice: ");
				string input = Console.ReadLine();
				switch (input)
				{
					case "1": return TaskStatus.ToDo;
					case "2": return TaskStatus.InProgress;
					case "3": return TaskStatus.Done;
					default:
						Console.WriteLine("Invalid choice. Enter 1, 2 or 3.");
						break;
				}
			}
		}

		public static int ReadMenuChoice(int min, int max)
		{
			while (true)
			{
				Console.Write("Enter your choice: ");
				string input = Console.ReadLine();
				if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
					return choice;
				Console.WriteLine($"Please enter a number between {min} and {max}.");
			}
		}
	}
}