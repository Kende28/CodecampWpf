using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodecampWpf
{
	public class Statisztika
	{
		public List<Course> Courses { get; set; } = new List<Course>();

		public bool LoadCourses()
		{
			try
			{
				Courses.Clear();
				var conn = Db.Open();
				var cmd = new MySqlCommand("SELECT id, name, type, length, instructor FROM records WHERE kind='course';", conn);
				var reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					var id = reader.GetInt32("id");
					var name = reader.GetString("name");
					var type = reader.GetString("type");
					var length = reader.GetInt32("length");
					var instructor = reader.GetString("instructor");

					Courses.Add(new Course(id, name, type, length, instructor));
				}
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
		}

		public void RunConsole()
		{
			if (!LoadCourses())
			{
				Console.WriteLine("Adatbázis hiba történt.");
				Console.ReadLine();
				return;
			}
			else
			{
				GroupCount();

				LongestCourse();
			
				SearchCourse();
			}
		}

		public void GroupCount()
		{
			var count = 0;
			foreach (var course in Courses)
			{
				if (course.Type == "group")
				{
					count++;
				}
			}
			Console.WriteLine($"Group képzések száma: {count}");
		}

		public void LongestCourse()
		{
			var longest = Courses[0];
			foreach (var course in Courses)
			{
				if (course.Length > longest.Length)
				{
					longest = course;
				}
			}

			Console.WriteLine($"Leghosszabb: {longest.Name} ({longest.Length})");
		}

		public void SearchCourse()
		{
			Console.WriteLine("Képzés neve:");
			var name = Console.ReadLine();

			foreach (var course in Courses)
			{
				if (course.Name == name)
				{
					Console.WriteLine($"Oktató: {course.Instructor}");
					return;
				}
			}
			Console.WriteLine("Nincs ilyen képzés");
		}
	}
}
