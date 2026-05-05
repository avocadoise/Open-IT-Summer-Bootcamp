using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Student
{
    public int id { get; set; }
    public string name { get; set; }
    public string course { get; set; }
    public List<double> grades { get; set; } = new();

    public Student(int id, string name, string course)
    {
        this.id = id;
        this.name = name;
        this.course = course;
        grades = new List<double>();
    }

    public double GetAverage()
    {
        if (grades.Count == 0) return 0;
        double sum = 0;
        foreach (double grade in grades)
        {
            sum += grade;
        }
        return sum / grades.Count;
    }

    public bool IsHonor()
    {
        return GetAverage() >= 87.0;
    }

    public override string ToString()
    {
        return $"{id} {name} {course} - Average Grade: {GetAverage():F2}";
    }
}

class MainClass
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();

        students.Add(new Student(1, "Mike Gomez", "IT"));
        students.Add(new Student(2, "Kurt Laja", "CS"));
        students.Add(new Student(3, "Roosc Zaño", "IT"));
        students.Add(new Student(4, "Ron Cada", "IT"));

        students[0].grades.AddRange(new double[] { 85.0, 90.0, 78.0 });
        students[1].grades.AddRange(new double[] { 92.0, 88.0, 95.0 });
        students[2].grades.AddRange(new double[] { 80.0, 82.0, 79.0 });
        students[3].grades.AddRange(new double[] { 88.0, 91.0, 87.0 });

        List<Student> rankedStudents = students
            .OrderByDescending(s => s.GetAverage())
            .ToList();

        Student topStudent = rankedStudents.First();

        Console.WriteLine("\n-----------------------------");
        Console.WriteLine($"Top Student: {topStudent.name} ({topStudent.course}) - Average Grade: {topStudent.GetAverage():F2}");

        Console.WriteLine($"\nHonor Students: {string.Join(", ", students.Where(s => s.IsHonor()).Select(s => s.name))}");

        Console.WriteLine($"\nCS: {students.Count(s => s.course == "CS")} students | IT: {students.Count(s => s.course == "IT")} students\n");

        Console.WriteLine("----- Overall Ranking -----");
        for (int i = 0; i < rankedStudents.Count; i++)
        {
            Console.WriteLine($"Rank {i + 1}: {rankedStudents[i].name} - Average Grade: {rankedStudents[i].GetAverage():F2}");
        }

        var topPerCourse = students
            .GroupBy(s => s.course)
            .Select(group => new
            {
                Course = group.Key,
                TopStudents = group
                    .OrderByDescending(s => s.GetAverage())
                    .Take(3)
                    .ToList()
            })
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("\n----- Top 3 Per Course -----");

        foreach (var group in topPerCourse)
        {
            sb.AppendLine($"Course: {group.Course}");

            for (int i = 0; i < group.TopStudents.Count; i++)
            {
                var student = group.TopStudents[i];
                sb.AppendLine($"  Top {i + 1}: {student.name} - Avg: {student.GetAverage():F2}");
            }

            sb.AppendLine();
        }
        sb.AppendLine("\n-----------------------------");
        string report = sb.ToString();

        Console.WriteLine(report);
    }
}