using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace StudentApp
{
    public enum Education { Master, Bachelor, SecondEducation }

    public interface IDateAndCopy
    {
        object DeepCopy();
        DateTime Date { get; init; }
    }

    // Базовий клас Person
    public class Person : IDateAndCopy
    {
        protected string _firstName;
        protected string _lastName;
        protected DateTime _birthDate;

        public Person(string firstName, string lastName, DateTime birthDate)
        {
            _firstName = firstName;
            _lastName = lastName;
            _birthDate = birthDate;
        }

        public Person() : this("Alex", "Smith", new DateTime(2002, 5, 15)) { }

        public string FirstName { get => _firstName; init => _firstName = value; }
        public string LastName { get => _lastName; init => _lastName = value; }
        public DateTime BirthDate { get => _birthDate; init => _birthDate = value; }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Person p = (Person)obj;
            return _firstName == p._firstName && _lastName == p._lastName && _birthDate == p._birthDate;
        }

        public static bool operator ==(Person? p1, Person? p2) => Equals(p1, p2);
        public static bool operator !=(Person? p1, Person? p2) => !Equals(p1, p2);
        public override int GetHashCode() => HashCode.Combine(_firstName, _lastName, _birthDate);

        public override string ToString() => $"{_firstName} {_lastName}, {_birthDate.ToShortDateString()}";
        public virtual string ToShortString() => $"{_firstName} {_lastName}";

        public virtual object DeepCopy() => new Person(_firstName, _lastName, _birthDate);
        public DateTime Date { get => _birthDate; init => _birthDate = value; }
    }

    // Клас Exam
    public class Exam : IDateAndCopy
    {
        public string SubjectName { get; set; }
        public int Grade { get; set; }
        public DateTime ExamDate { get; set; }

        public Exam(string subjectName, int grade, DateTime examDate)
        {
            SubjectName = subjectName;
            Grade = grade;
            ExamDate = examDate;
        }

        public Exam() : this("C# Programming", 4, DateTime.Now) { }

        public object DeepCopy() => new Exam(SubjectName, Grade, ExamDate);
        public DateTime Date { get => ExamDate; init => ExamDate = value; }
        public override string ToString() => $"{SubjectName}: {Grade} ({ExamDate.ToShortDateString()})";
    }

    // Клас Test
    public class Test
    {
        public string SubjectName { get; set; }
        public bool IsPassed { get; set; }

        public Test(string subjectName, bool isPassed)
        {
            SubjectName = subjectName;
            IsPassed = isPassed;
        }

        public Test() : this("Unknown", false) { }
        public override string ToString() => $"{SubjectName}: {(IsPassed ? "Passed" : "Failed")}";
    }

    // Клас Student
    public class Student : Person, IDateAndCopy, IEnumerable
    {
        private Education _degree;
        private int _groupNum;
        private ArrayList _testList = new ArrayList();
        private ArrayList _examList = new ArrayList();

        public Student(Person p, Education degree, int groupNum) : base(p.FirstName, p.LastName, p.BirthDate)
        {
            _degree = degree;
            _groupNum = groupNum;
        }

        public Student() : base()
        {
            _degree = Education.Bachelor;
            _groupNum = 305;
        }

        public Person PersonData
        {
            get => new Person(_firstName, _lastName, _birthDate);
            init
            {
                _firstName = value.FirstName;
                _lastName = value.LastName;
                _birthDate = value.BirthDate;
            }
        }

        public double AverageGrade
        {
            get
            {
                if (_examList.Count == 0) return 0;
                double sum = 0;
                foreach (Exam e in _examList) sum += e.Grade;
                return sum / _examList.Count;
            }
        }

        public int GroupNum
        {
            get => _groupNum;
            set
            {
                if (value <= 100 || value >= 699)
                    throw new ArgumentOutOfRangeException("GroupNum", "Group number must be between 101 and 698.");
                _groupNum = value;
            }
        }

        public void AddExams(params Exam[] exams) => _examList.AddRange(exams);
        public void AddTests(params Test[] tests) => _testList.AddRange(tests);

        public override string ToString() =>
            $"{base.ToString()}, {_degree}, Group: {_groupNum}\nExams: {string.Join(", ", _examList.ToArray())}\nTests: {string.Join(", ", _testList.ToArray())}";

        public override string ToShortString() => $"{base.ToShortString()}, {_degree}, Group: {_groupNum}, Avg Grade: {AverageGrade:F2}";

        public override object DeepCopy()
        {
            Student copy = new Student(new Person(_firstName, _lastName, _birthDate), _degree, _groupNum);
            foreach (Exam e in _examList) copy._examList.Add(e.DeepCopy());
            foreach (Test t in _testList) copy._testList.Add(new Test(t.SubjectName, t.IsPassed));
            return copy;
        }

        // Ітератор для всіх елементів (іспити + заліки) 
        public IEnumerable GetAllEvents()
        {
            foreach (Exam e in _examList) yield return e;
            foreach (Test t in _testList) yield return t;
        }

        // Стандартний ітератор для перетину предметів
        public IEnumerator GetEnumerator()
        {
            var tNames = _testList.Cast<Test>().Select(t => t.SubjectName);
            var eNames = _examList.Cast<Exam>().Select(e => e.SubjectName);
            return tNames.Intersect(eNames).GetEnumerator();
        }

        public IEnumerable GetExamsWithGradeGreater(int min)
        {
            foreach (Exam e in _examList) if (e.Grade > min) yield return e;
        }
    }

    class Program
    {
        static void Main()
        {
            // 1. Перевірка порівняння 
            Person p1 = new Person("Alex", "Smith", new DateTime(2002, 5, 15));
            Person p2 = new Person("Alex", "Smith", new DateTime(2002, 5, 15));
            Console.WriteLine("=== Person Equality Check ===");
            Console.WriteLine($"ReferenceEquals: {ReferenceEquals(p1, p2)}");
            Console.WriteLine($"Operator ==: {p1 == p2}");

            Student s = new Student(p1, Education.Bachelor, 305);

            s.AddExams(
                new Exam("C# Programming", 4, new DateTime(2025, 12, 20)),
                new Exam("Databases", 4, new DateTime(2025, 12, 15)),
                new Exam("AI Systems", 5, new DateTime(2025, 12, 18)),
                new Exam("System Analysis", 4, new DateTime(2025, 12, 24))
            );

            s.AddTests(
                new Test("Programming JS", true),
                new Test("Databases", true),
                new Test("C# Programming", true)
            );

            Console.WriteLine("\n=== Initial Student Data ===");
            Console.WriteLine(s.ToShortString());

            // 2. Вивід через PersonData
            Console.WriteLine("\n=== PersonData Property ===");
            Console.WriteLine(s.PersonData.ToString());

            // 3. Перевірка DeepCopy
            Student sCopy = (Student)s.DeepCopy();
            Console.WriteLine("\n--- DeepCopy Check ---");
            Console.WriteLine($"Original Avg: {s.AverageGrade:F2}");
            Console.WriteLine($"Copy Avg: {sCopy.AverageGrade:F2}");

            // 4. Перевірка виключної ситуації
            try { s.GroupNum = 800; }
            catch (Exception ex) { Console.WriteLine($"\nError Check: {ex.Message}"); }

            // 5. Вивід усіх подій (іспити + заліки)
            Console.WriteLine("\n--- All Exams and Tests ---");
            foreach (var ev in s.GetAllEvents()) Console.WriteLine(ev);

            // 6. Вивід через ітератор (Перетин предметів)
            Console.WriteLine("\n--- Subjects in both (Intersection) ---");
            foreach (string name in s) Console.WriteLine(name);
        }
    }
}