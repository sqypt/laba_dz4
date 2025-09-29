using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace l_dz4
{
    public interface IPrintable
    {
        void PrintInfo();
    }
    public interface ICalculatable
    {
        double CalculateAverage();
    }
    internal class Institut : IPrintable
    {
        public string Faculty { get; set; }

        public List<Course> Courses { get; set; } = new List<Course>();

        public void PrintInfo()
        {
            Console.WriteLine($"Институт: {Faculty}, кол-во курсов: {Courses.Count}");
        }
    }

    public class Course : IPrintable
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; } = new List<Group>();

        public void PrintInfo()
        {
            Console.WriteLine($"Курс: {Number}, кол-во групп: {Groups.Count}");
        }
    }

    public class Group : IPrintable, ICalculatable
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public double AverageMark
        {
            get
            {
                if (Students == null) return 0;
                return Students.Average(s => s.AverageMark);
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Группа: {Name}, средний балл: {AverageMark:F2}, кол-во студентов: {Students.Count}");
        }

        public double CalculateAverage()
        {
            return AverageMark;
        }
    }
    public class Student : IPrintable, ICalculatable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double AverageMark { get; set; }
        public bool Excellent => AverageMark >= 4.5;

        public void PrintInfo()
        {
            Console.WriteLine($"Студент: {LastName} {FirstName}, средний балл: {AverageMark:F2} {(Excellent ? "отличник" : "")}");
        }

        public double CalculateAverage()
        {
            return AverageMark;
        }
    }


}
