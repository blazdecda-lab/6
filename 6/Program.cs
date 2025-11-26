using System;
using System.Globalization;

namespace WorkloadApp
{
    І
    class SemesterControlInfo
    {
        
        protected string controlForm; 
        protected string scale;     
        protected DateTime examinationDate;
        protected DateTime resultsFillingDate;
        protected double hours;       

       
        public string ControlForm
        {
            get => controlForm;
            set => controlForm = value;
        }
        public string Scale
        {
            get => scale;
            set => scale = value;
        }
        public DateTime ExaminationDate
        {
            get => examinationDate;
            set => examinationDate = value;
        }
        public DateTime ResultsFillingDate
        {
            get => resultsFillingDate;
            set => resultsFillingDate = value;
        }
        public double Hours
        {
            get => hours;
            set => hours = value;
        }

        public SemesterControlInfo()
        {
            controlForm = "Undefined";
            scale = "5-point";
            examinationDate = DateTime.Today;
            resultsFillingDate = DateTime.Today;
            hours = 1.0;
        }

        public SemesterControlInfo(string controlForm, string scale, DateTime examDate, DateTime resultsDate, double hours)
        {
            this.controlForm = controlForm;
            this.scale = scale;
            this.examinationDate = examDate;
            this.resultsFillingDate = resultsDate;
            this.hours = hours;
        }

       
        public SemesterControlInfo(string controlForm, string scale, DateTime examDate, double hours)
        {
            this.controlForm = controlForm;
            this.scale = scale;
            this.examinationDate = examDate;
            this.resultsFillingDate = examDate;
            this.hours = hours;
        }

        
        public SemesterControlInfo(SemesterControlInfo other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            this.controlForm = other.controlForm;
            this.scale = other.scale;
            this.examinationDate = other.examinationDate;
            this.resultsFillingDate = other.resultsFillingDate;
            this.hours = other.hours;
        }

       
        public double GetTotalTime(int studentsCount)
        {
            if (studentsCount < 0) throw new ArgumentOutOfRangeException(nameof(studentsCount));
            return hours * studentsCount;
        }

        
        public bool IsHappeningToday()
        {
            return examinationDate.Date == resultsFillingDate.Date;
        }

        
        public override string ToString()
        {
            return $"ControlForm: {controlForm}, Scale: {scale}, ExamDate: {examinationDate:yyyy-MM-dd}, ResultsDate: {resultsFillingDate:yyyy-MM-dd}, HoursPerStudent: {hours}";
        }
    }

    
    class TeachersWorkload
    {
        
        protected string subjectName;
        protected string semester;
        protected int studentsCount;
        protected SemesterControlInfo semesterControl;

        
        public string SubjectName
        {
            get => subjectName;
            set => subjectName = value;
        }
        public string Semester
        {
            get => semester;
            set => semester = value;
        }
        public int StudentsCount
        {
            get => studentsCount;
            set => studentsCount = value;
        }
        public SemesterControlInfo SemesterControl
        {
            get => semesterControl;
            set => semesterControl = value;
        }

        
        public TeachersWorkload()
        {
            subjectName = "Undefined";
            semester = "Undefined";
            studentsCount = 0;
            semesterControl = new SemesterControlInfo();
        }

        
        public TeachersWorkload(string subjectName, string semester, int studentsCount)
        {
            this.subjectName = subjectName;
            this.semester = semester;
            this.studentsCount = studentsCount;
            this.semesterControl = new SemesterControlInfo(); // дефолтний контроль
        }

        
        public TeachersWorkload(string subjectName, string semester, int studentsCount, SemesterControlInfo control)
        {
            this.subjectName = subjectName;
            this.semester = semester;
            this.studentsCount = studentsCount;
            // робимо копію control щоб уникнути спільного посилання
            this.semesterControl = control != null ? new SemesterControlInfo(control) : new SemesterControlInfo();
        }

        
        public TeachersWorkload(TeachersWorkload other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            this.subjectName = other.subjectName;
            this.semester = other.semester;
            this.studentsCount = other.studentsCount;
            this.semesterControl = other.semesterControl != null ? new SemesterControlInfo(other.semesterControl) : null;
        }

        
        public override string ToString()
        {
            string controlStr = semesterControl != null ? semesterControl.ToString() : "No control info";
            return $"Subject: {subjectName}, Semester: {semester}, Students: {studentsCount}, [{controlStr}]";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TeachersWorkload[] arr = null;
            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 - Створити масив об'єктів (ввести з клавіатури)");
                Console.WriteLine("2 - Вивести всі об'єкти");
                Console.WriteLine("3 - Вивести один об'єкт (за індексом)");
                Console.WriteLine("4 - Демонстраційні дані (швидке заповнення)");
                Console.WriteLine("5 - Вийти");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        arr = CreateArray();
                        break;
                    case "2":
                        PrintAll(arr);
                        break;
                    case "3":
                        PrintSingleFromArray(arr);
                        break;
                    case "4":
                        arr = DemoArray();
                        Console.WriteLine("Демонстраційні дані створено.");
                        break;
                    case "5":
                        Console.WriteLine("Вихід.");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        
        public static TeachersWorkload[] CreateArray()
        {
            int n = ReadInt("Введіть кількість об'єктів (n): ", min: 1);
            TeachersWorkload[] arr = new TeachersWorkload[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nВведіть дані для об'єкта #{i}:");

                string subject = ReadString($"Назва дисципліни: ");
                string semester = ReadString($"Семестр (наприклад 'Autumn-2025' або '1'): ");
                int students = ReadInt($"Кількість студентів: ", min: 0);

                Console.WriteLine("Введіть інформацію про підсумковий контроль:");
                string form = ReadString("Форма контролю (Exam/Credit): ");
                string scale = ReadString("Шкала оцінювання (5/100): ");
                DateTime examDate = ReadDateTime("Дата проведення (yyyy-MM-dd): ");
                DateTime resultsDate = ReadDateTime("Дата заповнення відомостей (yyyy-MM-dd): ");
                double hours = ReadDouble("Годин на одного студента (наприклад 1.5): ", min: 0);

                var control = new SemesterControlInfo(form, scale, examDate, resultsDate, hours);
                arr[i] = new TeachersWorkload(subject, semester, students, control);
            }

            Console.WriteLine($"\nМасив з {n} об'єктів створено.");
            return arr;
        }

        
        public static void PrintOne(TeachersWorkload obj)
        {
            if (obj == null)
            {
                Console.WriteLine("Об'єкт рівний null.");
                return;
            }
            Console.WriteLine("\n---- Об'єкт ----");
            Console.WriteLine(obj.ToString());
            Console.WriteLine("-----------------");
            
            if (obj.SemesterControl != null)
            {
                Console.WriteLine($"Загальна тривалість для {obj.StudentsCount} студентів: {obj.SemesterControl.GetTotalTime(obj.StudentsCount)} год.");
                Console.WriteLine($"Exam and filling same day? {obj.SemesterControl.IsHappeningToday()}");
            }
        }

        
        public static void PrintAll(TeachersWorkload[] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                Console.WriteLine("Масив порожній або ще не створений.");
                return;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"\nІндекс {i}:");
                PrintOne(arr[i]);
            }
        }

        
        private static void PrintSingleFromArray(TeachersWorkload[] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                Console.WriteLine("Масив порожній або ще не створений.");
                return;
            }
            int idx = ReadInt($"Введіть індекс об'єкта (0..{arr.Length - 1}): ", min: 0, max: arr.Length - 1);
            PrintOne(arr[idx]);
        }

        
        private static TeachersWorkload[] DemoArray()
        {
            var c1 = new SemesterControlInfo("Exam", "100", DateTime.Today.AddDays(7), DateTime.Today.AddDays(7), 2.0);
            var c2 = new SemesterControlInfo("Credit", "5", DateTime.Today.AddDays(1), DateTime.Today.AddDays(1), 0.5);
            var t1 = new TeachersWorkload("Mathematics", "1", 30, c1);
            var t2 = new TeachersWorkload("Physics", "1", 24, c2);
            var t3 = new TeachersWorkload("Programming", "2", 28, new SemesterControlInfo("Exam", "100", DateTime.Today.AddDays(14), 1.25));
            return new TeachersWorkload[] { t1, t2, t3 };
        }

        #region Input helpers
        private static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (int.TryParse(s, out int val))
                {
                    if (val < min || val > max)
                    {
                        Console.WriteLine($"Значення повинно бути в діапазоні [{min}..{max}].");
                        continue;
                    }
                    return val;
                }
                Console.WriteLine("Невірний формат цілих чисел. Спробуйте ще раз.");
            }
        }

        private static double ReadDouble(string prompt, double min = double.MinValue, double max = double.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    if (val < min || val > max)
                    {
                        Console.WriteLine($"Значення повинно бути в діапазоні [{min}..{max}].");
                        continue;
                    }
                    return val;
                }
                Console.WriteLine("Невірний формат числа. Використовуйте крапку як роздільник (наприклад 1.5).");
            }
        }

        private static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
               
                if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt;
               
                if (DateTime.TryParse(s, out dt))
                    return dt;

                Console.WriteLine("Невірний формат дати. Введіть у форматі yyyy-MM-dd (наприклад 2025-11-18).");
            }
        }

        private static string ReadString(string prompt)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            return string.IsNullOrWhiteSpace(s) ? "Undefined" : s.Trim();
        }
        #endregion
    }
}
