using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SR1
{
    public class Student
    {
        public string FullName { get; set; }
        public string Group { get; set; }
        public int Course { get; set; }
        public FormOfStudy Form { get; set; }
        public double AverageScore { get; set; }
        public List<ExamResult> ExamResults { get; set; } = new List<ExamResult>();

        // Специальное свойство для красивого вывода экзаменов в одну ячейку DataGrid
        public string ExamResultsDisplay => string.Join(" | ", ExamResults.Select(r => $"{r.Points} б. ({r.Grade})"));

        public Student(string fullName, string group, int course, FormOfStudy form, double averageScore)
        {
            FullName = fullName;
            Group = group;
            Course = course;
            Form = form;
            AverageScore = averageScore;
        }
    }
}
