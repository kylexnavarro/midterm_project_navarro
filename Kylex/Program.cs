using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace StudentConsole
{
    class Person
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Course { get; set; }
        public string? Year { get; set; }
        public string? Status { get; set; }

        public DateTime? BirthDate { get; set; }

        public int Age
        {
            get
            {
                if (BirthDate == null)
                {
                    return 0;
                }

                DateTime today = DateTime.Today;
                int age = today.Year - BirthDate.Value.Year;

                if (BirthDate.Value.Date > today.AddYears(-age))
                {
                    age--;
                }

                return age;
            }
        }

        public List<ClassSubject>? Subjects { get; set; } = new List<ClassSubject>();
    }

    class ClassSubject
    {
        public string? Code { get; set; }
        public string? Title { get; set; }
        public decimal? Grade { get; set; }
    }

    class Storage
    {
        public static List<Person> studentList = new List<Person>();
        private static readonly string txtFilePath = "students.txt";

        static Storage()
        {
            if (File.Exists(txtFilePath))
            {
                string jsonString = File.ReadAllText(txtFilePath);
                var loadedList = JsonSerializer.Deserialize<List<Person>>(jsonString);
                if (loadedList != null)
                {
                    studentList = loadedList;
                }
            }
        }

        public static void SaveToTxtFile()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string jsonString = JsonSerializer.Serialize(studentList, options);
                File.WriteAllText(txtFilePath, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to file: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            bool running = true;

            while (running)
            {
                int choice = ShowMenu();

                if (choice == 1)
                {
                    RegisterStudent();
                }
                else if (choice == 2)
                {
                    EnrollStudent();
                }
                else if (choice == 3)
                {
                    EnterGrades();
                }
                else if (choice == 4)
                {
                    ShowGrades();
                }
                else if (choice == 5)
                {
                    Storage.SaveToTxtFile();
                    running = false;
                }
            }
        }

        static int ShowMenu()
        {
            Console.Clear();

            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║           STUDENT SYSTEM             ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║ 1. Register Student                  ║");
            Console.WriteLine("║ 2. Enroll Student Subjects           ║");
            Console.WriteLine("║ 3. Enter Grades                      ║");
            Console.WriteLine("║ 4. Show Grades by Student            ║");
            Console.WriteLine("║ 5. Exit                              ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("Enter choice: ");

            int number;

            while (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > 5)
            {
                Console.Write("Invalid choice. Enter 1-5: ");
            }

            return number;
        }

        static void RegisterStudent()
        {
            Console.Clear();

            Person student = new Person();

            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║        REGISTER STUDENT      ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.WriteLine();

            student.Id = AskStudentId();
            student.FirstName = AskName("First Name");
            student.LastName = AskName("Last Name");
            student.BirthDate = AskBirthDate();
            student.Course = AskCourse();
            student.Year = AskYear();

            student.Status = "Registered";

            Storage.studentList.Add(student);
            Storage.SaveToTxtFile();

            Console.WriteLine();
            Console.WriteLine("Student successfully registered.");
            Pause();
        }

        static string AskStudentId()
        {
            string? id = null;

            while (true)
            {
                Console.Write("Student ID: ");
                id = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(id))
                {
                    if (Storage.studentList.Any(s => s.Id == id))
                    {
                        Console.WriteLine("Student ID already exists. Please enter a unique ID.");
                    }
                    else
                    {
                        return id;
                    }
                }
                else
                {
                    Console.WriteLine("ID cannot be empty.");
                }
            }
        }

        static string AskName(string label)
        {
            string? name = null;

            while (true)
            {
                Console.Write(label + ": ");
                name = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(name) && IsValidName(name))
                {
                    return name;
                }
                else
                {
                    Console.WriteLine("Only letters and spaces allowed.");
                }
            }
        }

        static bool IsValidName(string text)
        {
            foreach (char letter in text)
            {
                if (!char.IsLetter(letter) && letter != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        static DateTime AskBirthDate()
        {
            DateTime birth;

            while (true)
            {
                Console.Write("Birthdate (YYYY-MM-DD): ");
                string? input = Console.ReadLine();

                if (DateTime.TryParse(input, out birth))
                {
                    if (birth <= DateTime.Today)
                    {
                        return birth;
                    }
                }

                Console.WriteLine("Invalid birthdate.");
            }
        }

        static string AskCourse()
        {
            string? course = null;

            while (true)
            {
                Console.Write("Course (BSIT / BSME): ");
                course = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(course))
                {
                    course = course.ToUpper();

                    if (course == "BSIT" || course == "BSME")
                    {
                        return course;
                    }
                }

                Console.WriteLine("Invalid course.");
            }
        }

        static string AskYear()
        {
            string? year = null;

            while (true)
            {
                Console.Write("Year Level (1-4): ");
                year = Console.ReadLine();

                if (year == "1" || year == "2" || year == "3" || year == "4")
                {
                    return year;
                }

                Console.WriteLine("Invalid year level.");
            }
        }

        static void EnrollStudent()
        {
            Console.Clear();

            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║        ENROLL SUBJECTS       ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            string? id = Console.ReadLine();

            Person? student = Storage.studentList.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            student.Subjects = CreateSubjects(student.Course);
            student.Status = "Enrolled";
            Storage.SaveToTxtFile();

            Console.WriteLine();
            Console.WriteLine("Assigned Subjects:");
            Console.WriteLine("────────────────────────────────");

            foreach (ClassSubject subject in student.Subjects)
            {
                Console.WriteLine(subject.Code + " - " + subject.Title);
            }

            Pause();
        }

        static List<ClassSubject> CreateSubjects(string? course)
        {
            List<ClassSubject> subjectList = new List<ClassSubject>();

            if (course == "BSIT")
            {
                subjectList.Add(new ClassSubject { Code = "COMP 102IT", Title = "Computer Applications" });
                subjectList.Add(new ClassSubject { Code = "IT 104A", Title = "Computer Programming 2, Lec." });
                subjectList.Add(new ClassSubject { Code = "IT 104B", Title = "Computer Programming 2, Lab." });
                subjectList.Add(new ClassSubject { Code = "IT 105A", Title = "Platform Technologies" });
                subjectList.Add(new ClassSubject { Code = "IT 106A", Title = "IT Social and Professional Issues" });
                subjectList.Add(new ClassSubject { Code = "GEC 103A", Title = "Understanding the Self" });
                subjectList.Add(new ClassSubject { Code = "GEC 104A", Title = "Arts Appreciation" });
                subjectList.Add(new ClassSubject { Code = "RZL 101A", Title = "Life and Works of Rizal" });
                subjectList.Add(new ClassSubject { Code = "PE 102A", Title = "Physical Education 2" });
                subjectList.Add(new ClassSubject { Code = "THEO 102A", Title = "Scriptures, the Sacraments and Liturgy" });
            }
            else
            {
                subjectList.Add(new ClassSubject { Code = "ME 101", Title = "Engineering Drawing" });
                subjectList.Add(new ClassSubject { Code = "ME 102", Title = "Engineering Mechanics" });
                subjectList.Add(new ClassSubject { Code = "ME 103", Title = "Thermodynamics" });
                subjectList.Add(new ClassSubject { Code = "ME 104", Title = "Fluid Mechanics" });
                subjectList.Add(new ClassSubject { Code = "ME 105", Title = "Engineering Mathematics" });
                subjectList.Add(new ClassSubject { Code = "ME 106", Title = "Materials Science" });
                subjectList.Add(new ClassSubject { Code = "RZL 101A", Title = "Life and Works of Rizal" });
                subjectList.Add(new ClassSubject { Code = "GEC 104A", Title = "Arts Appreciation" });
                subjectList.Add(new ClassSubject { Code = "PE 102A", Title = "Physical Education 2" });
            }

            return subjectList;
        }

        static void EnterGrades()
        {
            Console.Clear();

            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║         ENTER GRADES         ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            string? id = Console.ReadLine();

            Person? student = Storage.studentList.FirstOrDefault(s => s.Id == id);

            if (student == null || student.Status != "Enrolled")
            {
                Console.WriteLine("Student not ready for grading.");
                Pause();
                return;
            }

            foreach (ClassSubject subject in student.Subjects!)
            {
                decimal gradeValue;

                while (true)
                {
                    Console.Write("Grade for " + subject.Title + ": ");
                    string? text = Console.ReadLine();

                    if (decimal.TryParse(text, out gradeValue))
                    {
                        subject.Grade = gradeValue;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid grade.");
                    }
                }
            }

            student.Status = "Graded";
            Storage.SaveToTxtFile();

            Console.WriteLine();
            Console.WriteLine("Grades saved successfully.");
            Pause();
        }

        static void ShowGrades()
        {
            Console.Clear();

            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║        STUDENT GRADES        ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            string? id = Console.ReadLine();

            Person? student = Storage.studentList.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine(student.LastName + ", " + student.FirstName);
            Console.WriteLine("Course: " + student.Course);
            Console.WriteLine("Year: " + student.Year);
            Console.WriteLine("Birthdate: " + student.BirthDate?.ToString("yyyy-MM-dd"));
            Console.WriteLine("Age: " + student.Age);
            Console.WriteLine();

            Console.WriteLine("════════════════════════════════════════════");

            foreach (ClassSubject subject in student.Subjects!)
            {
                Console.WriteLine(subject.Code + " | " + subject.Title + " | Grade: " + subject.Grade);
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}