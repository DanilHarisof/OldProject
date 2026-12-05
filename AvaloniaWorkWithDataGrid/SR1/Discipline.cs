using System;
using System.Collections.Generic;
using System.Text;

namespace SR1
{
    public class Discipline
    {
        public string Name { get; set; }
        public string Teacher { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public Discipline(string name, string teacher)
        {
            Name = name;
            Teacher = teacher;
        }
    }
}
