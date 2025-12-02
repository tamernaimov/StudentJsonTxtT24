using StudentJsonTxt.Models;
using System.Collections.Generic;

namespace StudentJsonTxt.Repositories
{
    public class StudentRepositoryTxt
    {
        private readonly string _filePath;
        public StudentRepositoryTxt(string filePath = "students.txt")
        {
            _filePath = filePath;
        }

        public void Save(List<Student> students)
        {
            var lines = new List<string>();
            foreach (var s in students)
            {
                lines.Add($"{s.Name};{s.Grade}");
            }
            File.AppendAllLines(_filePath, lines);  
        }

        public List<Student> Load()
        {
            List<Student> list = new List<Student>();

            if (!File.Exists(_filePath))
                return list;

            string[] lines = File.ReadAllLines(_filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length != 2)
                    continue;

                string name = parts[0];
                if (!int.TryParse(parts[1], out int grade))
                    continue;

                list.Add(new Student(name, grade));
            }

            return list;
        }

    }
}