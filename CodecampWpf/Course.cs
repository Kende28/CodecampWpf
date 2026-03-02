using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodecampWpf
{
	public class Course
	{
		public int Id { get; }
		public string Name { get; }
		public string Type { get; }
		public int Length { get; }
		public string Instructor {  get; set; }

		public Course(int id, string name, string type, int length, string instructor) 
		{
			Id = id;
			Name = name;
			Type = type;
			Length = length;
			Instructor = instructor;
		}

		public override string ToString()
		{
			return $"{Id} {Name} ({Type}) {Length} perc - Oktató: {Instructor}";
		}
	}
}
