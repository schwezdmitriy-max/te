using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ДЗ_аналитик
{
    public class Student
    {
        public string FullName { get; set; }
        public string GroupName { get; set; }
        public int Age { get; set; }
        public double AverageGrade { get; set; }
    }

    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var students = new List<Student>
            {
               // здесь самые крутые
                new Student { FullName = "Телефон Саша", GroupName = "ИС-21", Age = 19, AverageGrade = 4.5 },
                new Student { FullName = "Крутов Амир", GroupName = "ИС-21", Age = 20, AverageGrade = 4.9 },
                new Student { FullName = "ТожеКрутов Дима", GroupName = "ПИ-22", Age = 18, AverageGrade = 3.8 },
                new Student { FullName = "Нетелефонов Платон", GroupName = "ПИ-22", Age = 19, AverageGrade = 4.2 },
                new Student { FullName = "Опоздунов Кирилл", GroupName = "ПИ-22", Age = 21, AverageGrade = 4.7 },
                new Student { FullName = "Крутой Демьян", GroupName = "БД-20", Age = 20, AverageGrade = 5.0 }
            };
            var groupReport = students
                .GroupBy(s => s.GroupName)
                .Select(group => new
                {
                    GroupName = group.Key,
                    StudentCount = group.Count(),
                    AverageAge = group.Average(s => s.Age),
                    MaxAverageGrade = group.Max(s => s.AverageGrade)
                })
                .ToList();

            Console.WriteLine("ОТчет:");
            foreach (var item in groupReport)
            {
                Console.WriteLine($"группа: {item.GroupName}");
                Console.WriteLine($"количество студентов: {item.StudentCount}");
                Console.WriteLine($"средний возраст: {item.AverageAge:F1} лет");
                Console.WriteLine($"максимальный средний балл: {item.MaxAverageGrade:F2}\n");
            }
        }
    }
}