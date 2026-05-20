using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD
{
    // ==============================
    // INHERITANCE (KẾ THỪA)
    // Student kế thừa Person
    // ==============================
    class Student : Person
    {
        // ==============================
        // ENCAPSULATION (ĐÓNG GÓI)
        // ==============================
        private List<Subject> subjects = new List<Subject>();

        public List<Subject> Subjects
        {
            get { return subjects; }
            set { subjects = value; }
        }

        public int TotalCredits
        {
            get { return subjects.Sum(s => s.Credits); }
        }

        public void AddSubject(Subject s)
        {
            subjects.Add(s);
        }

        // ==============================
        // POLYMORPHISM (ĐA HÌNH)
        // ==============================
        public override void Display()
        {
            Console.WriteLine($"MSSV: {Id}, Tên: {Name}, Tổng TC: {TotalCredits}");
        }

        public void DisplayDetail()
        {
            Display();
            Console.WriteLine("Danh sách môn học:");
            foreach (var s in subjects)
            {
                Console.WriteLine($" - {s.Name} | TC: {s.Credits} | Điểm: {s.Score}");
            }
        }
    }
}
