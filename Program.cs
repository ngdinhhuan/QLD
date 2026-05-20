using QLD;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySinhVien
{
    class Program
    {
        static List<Student> students = new List<Student>()
{
    new Student
    {
        Id = "SV01",
        Name = "Nguyen Van A",
        Subjects = new List<Subject>
        {
            new Subject { Name = "Lap trinh C#", Credits = 3, Score = 8.5 },
            new Subject { Name = "Co so du lieu", Credits = 4, Score = 7.5 }
        }
    },
    new Student
    {
        Id = "SV02",
        Name = "Tran Thi B",
        Subjects = new List<Subject>
        {
            new Subject { Name = "Mang may tinh", Credits = 3, Score = 9 },
            new Subject { Name = "He dieu hanh", Credits = 4, Score = 8 }
        }
    }
};

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            InitData();
            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Nhập sinh viên");
                Console.WriteLine("2. Hiển thị danh sách");
                Console.WriteLine("3. Tìm sinh viên");
                Console.WriteLine("4. Hiển thị chi tiết môn học");
                Console.WriteLine("5. Sinh viên năm 3 (>=85 tín chỉ)");
                Console.WriteLine("6. Sắp xếp theo tên");
                Console.WriteLine("0. Thoát");

                Console.Write("Chọn: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        InputStudent();
                        break;
                    case 2:
                        DisplayStudents();
                        break;
                    case 3:
                        SearchStudent();
                        break;
                    case 4:
                        ShowDetail();
                        break;
                    case 5:
                        Year3Students();
                        break;
                    case 6:
                        SortByName();
                        break;
                    case 0:
                        return;
                }
            }
        }

        static void InitData()
        {
            Student st1 = new Student { Id = "SV01", Name = "Nguyen Van A" };
            st1.AddSubject(new Subject { Name = "C#", Credits = 3, Score = 8 });
            st1.AddSubject(new Subject { Name = "SQL", Credits = 4, Score = 7 });

            Student st2 = new Student { Id = "SV02", Name = "Le Thi B" };
            st2.AddSubject(new Subject { Name = "Java", Credits = 3, Score = 9 });
            st2.AddSubject(new Subject { Name = "Python", Credits = 3, Score = 8.5 });

            students.Add(st1);
            students.Add(st2);
        }
        static void InputStudent()
        {
            Console.Write("Nhập MSSV: ");
            string id = Console.ReadLine();

            Console.Write("Nhập tên: ");
            string name = Console.ReadLine();

            Student st = new Student { Id = id, Name = name };

            Console.Write("Số môn học: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Subject sub = new Subject();

                Console.Write("Tên môn: ");
                sub.Name = Console.ReadLine();

                Console.Write("Tín chỉ: ");
                sub.Credits = int.Parse(Console.ReadLine());

                Console.Write("Điểm: ");
                sub.Score = double.Parse(Console.ReadLine());

                st.AddSubject(sub);
            }

            students.Add(st);
        }

        static void DisplayStudents()
        {
            foreach (var st in students)
            {
                st.Display();
            }
        }

        static void SearchStudent()
        {
            Console.Write("Nhập tên cần tìm: ");
            string keyword = Console.ReadLine();

            var result = students.Where(s => s.Name.ToLower().Contains(keyword.ToLower()));

            foreach (var st in result)
            {
                st.Display();
            }
        }

        static void ShowDetail()
        {
            Console.Write("Nhập MSSV: ");
            string id = Console.ReadLine();

            var st = students.FirstOrDefault(s => s.Id == id);

            if (st != null)
                st.DisplayDetail();
            else
                Console.WriteLine("Không tìm thấy!");
        }

        static void Year3Students()
        {
            var result = students.Where(s => s.TotalCredits >= 85);

            Console.WriteLine("Sinh viên năm 3:");
            foreach (var st in result)
            {
                st.Display();
            }
        }

        static void SortByName()
        {
            students = students.OrderBy(s => s.Name).ToList();
            Console.WriteLine("Đã sắp xếp!");
            DisplayStudents();
        }
    }
}