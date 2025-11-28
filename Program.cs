using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace laba5
{
    internal class Program
    {
        // Базовый класс для пользовательских исключений университетской системы
        class UniversityException : Exception
        {
            public UniversityException(string message) : base(message) { }
            public UniversityException(string message, Exception innerException) : base(message, innerException) { }

            public virtual void LogError()
            {
                Console.WriteLine($"[UNIVERSITY ERROR] {DateTime.Now}: {Message}");
            }
        }

        // Специализированные исключения
        class UniversityStackOverflowException : UniversityException
        {
            public UniversityStackOverflowException(string operation)
                : base($"Stack overflow occurred during: {operation}. Operation is too complex.") { }

            public override void LogError()
            {
                Console.WriteLine($"[STACK OVERFLOW] {DateTime.Now}: {Message}");
            }
        }

        class UniversityArrayTypeMismatchException : UniversityException
        {
            public UniversityArrayTypeMismatchException(string arrayName, string expectedType, string actualType)
                : base($"Array '{arrayName}' type mismatch. Expected: {expectedType}, Actual: {actualType}") { }

            public override void LogError()
            {
                Console.WriteLine($"[ARRAY TYPE MISMATCH] {DateTime.Now}: {Message}");
            }
        }

        class UniversityDivideByZeroException : UniversityException
        {
            public UniversityDivideByZeroException(string operation)
                : base($"Division by zero in: {operation}. Cannot perform calculation.") { }

            public override void LogError()
            {
                Console.WriteLine($"[DIVIDE BY ZERO] {DateTime.Now}: {Message}");
            }
        }

        class UniversityIndexOutOfRangeException : UniversityException
        {
            public UniversityIndexOutOfRangeException(string collectionName, int index, int maxIndex)
                : base($"Index {index} is out of range for '{collectionName}'. Valid range: 0-{maxIndex}") { }

            public override void LogError()
            {
                Console.WriteLine($"[INDEX OUT OF RANGE] {DateTime.Now}: {Message}");
            }
        }

        class UniversityInvalidCastException : UniversityException
        {
            public UniversityInvalidCastException(string fromType, string toType)
                : base($"Invalid cast from {fromType} to {toType}") { }

            public override void LogError()
            {
                Console.WriteLine($"[INVALID CAST] {DateTime.Now}: {Message}");
            }
        }

        class UniversityOutOfMemoryException : UniversityException
        {
            public UniversityOutOfMemoryException(string operation, long requestedMemory)
                : base($"Out of memory in: {operation}. Requested: {requestedMemory} bytes") { }      

            public override void LogError()
            {
                Console.WriteLine($"[OUT OF MEMORY] {DateTime.Now}: {Message}");
                Console.WriteLine("[ADVICE] Try to load data in smaller batches or optimize memory usage.");
            }
        }

        class UniversityOverflowException : UniversityException
        {
            public UniversityOverflowException(string operation, string value)
                : base($"Arithmetic overflow in: {operation}. Value: {value}") { }

            public override void LogError()
            {
                Console.WriteLine($"[OVERFLOW] {DateTime.Now}: {Message}");
            }
        }

        class Student
        {
            public string Institute;
            public string Department;
            public int Course;
            public string Group;
            public string Name;

            public Student(string name, string group, int course, string department, string institute)
            {
                Name = name;
                Group = group;
                Course = course;
                Department = department;
                Institute = institute;
            }
        }

        class Subject
        {
            public string Name;
            public string Department;

            public Subject(string name, string department)
            {
                Name = name;
                Department = department;
            }
        }

        class Group
        {
            public string Name;
            public List<Student> Students = new List<Student>();
        }

        class Department
        {
            public string Name;
            public List<Group> Groups = new List<Group>();
            public List<Subject> Subjects = new List<Subject>();
        }

        class Institute
        {
            public string Name;
            public List<Department> Departments = new List<Department>();
        }

        static List<Institute> institutes = new List<Institute>();
        static List<Student> allStudents = new List<Student>();
        static List<Subject> allSubjects = new List<Subject>();

        static void Main(string[] args)
        {
            // Установка обработчиков исключений
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            while (true)
            {
                try
                {
                    Console.WriteLine("МЕНЮ");
                    Console.WriteLine("1. Добавить институт");
                    Console.WriteLine("2. Добавить кафедру");
                    Console.WriteLine("3. Добавить группу");
                    Console.WriteLine("4. Добавить студента");
                    Console.WriteLine("5. Добавить предмет");
                    Console.WriteLine("6. Показать всех студентов");
                    Console.WriteLine("7. Показать все кафедры и предметы");
                    Console.WriteLine("8. Сохранить в файл");
                    Console.WriteLine("9. Загрузить из файла");
                    Console.WriteLine("10. Тест исключений");
                    Console.WriteLine("0. Выход");
                    Console.Write("Выберите пункт: ");
                    string choice = Console.ReadLine();
                    Console.WriteLine('\n');

                    if (choice == "1") AddInstitute();
                    else if (choice == "2") AddDepartment();
                    else if (choice == "3") AddGroup();
                    else if (choice == "4") AddStudent();
                    else if (choice == "5") AddSubject();
                    else if (choice == "6") ShowAllStudents();
                    else if (choice == "7") ShowAllDepartmentsWithSubjects();
                    else if (choice == "8") SaveToFile();
                    else if (choice == "9") LoadFromFile();
                    else if (choice == "10") TestExceptions();
                    else if (choice == "0") break;
                }
                catch (UniversityException uex)
                {
                    uex.LogError();
                    Console.WriteLine("Продолжаем работу...\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[UNEXPECTED ERROR] {ex.GetType().Name}: {ex.Message}");
                    Console.WriteLine("Продолжаем работу...\n");
                }
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            Console.WriteLine($"\n[CRITICAL ERROR] {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine("Программа будет закрыта. Нажмите любую клавишу...");
            Console.ReadKey();
            Environment.Exit(1);
        }

        static void TestExceptions()
        {
            Console.WriteLine("Тестирование обработки исключений:");
            Console.WriteLine("1. StackOverflowException");
            Console.WriteLine("2. ArrayTypeMismatchException");
            Console.WriteLine("3. DivideByZeroException");
            Console.WriteLine("4. IndexOutOfRangeException");
            Console.WriteLine("5. InvalidCastException");
            Console.WriteLine("6. OutOfMemoryException");
            Console.WriteLine("7. OverflowException");
            Console.Write("Выберите исключение для теста: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        TestStackOverflow();
                        break;
                    case "2":
                        TestArrayTypeMismatch();
                        break;
                    case "3":
                        TestDivideByZero();
                        break;
                    case "4":
                        TestIndexOutOfRange();
                        break;
                    case "5":
                        TestInvalidCast();
                        break;
                    case "6":
                        TestOutOfMemory();
                        break;
                    case "7":
                        TestOverflow();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
            catch (UniversityException uex)
            {
                uex.LogError();
            }
        }

        static void TestStackOverflow()
        {
            // Имитация stack overflow через рекурсию
            try
            {
                RecursiveMethod(0);
            }
            catch (StackOverflowException)
            {
                throw new UniversityStackOverflowException("рекурсивный расчет статистики студентов");
            }
        }

        static void RecursiveMethod(int depth)
        {
            // В C# 7.3 StackOverflowException может не всегда перехватываться,
            // но мы имитируем ситуацию
            if (depth > 1000)
            {
                // В реальном приложении это может вызвать StackOverflowException
                // Для демонстрации имитируем его
                throw new StackOverflowException();
            }
            RecursiveMethod(depth + 1);
        }

        static void TestArrayTypeMismatch()
        {
            try
            {
                object[] array = new Student[10];
                array[0] = new Subject("Math", "CS"); // Это вызовет ArrayTypeMismatchException
            }
            catch (ArrayTypeMismatchException)
            {
                throw new UniversityArrayTypeMismatchException("students array", "Student", "Subject");
            }
        }

        static void TestDivideByZero()
        {
            try
            {
                int totalStudents = allStudents.Count;
                int average = totalStudents / 0; // Деление на ноль
            }
            catch (DivideByZeroException)
            {
                throw new UniversityDivideByZeroException("расчет среднего количества студентов");
            }
        }

        static void TestIndexOutOfRange()
        {
            try
            {
                if (institutes.Count > 0)
                {
                    var department = institutes[0].Departments[100]; // Выход за границы
                }
                else
                {
                    throw new UniversityIndexOutOfRangeException("institutes", 0, -1);
                }
            }
            catch (IndexOutOfRangeException)
            {
                throw new UniversityIndexOutOfRangeException("departments", 100,
                    institutes.Count > 0 ? institutes[0].Departments.Count - 1 : -1);
            }
        }

        static void TestInvalidCast()
        {
            try
            {
                object obj = new Student("Test", "Group", 1, "Dept", "Inst");
                Subject subject = (Subject)obj; // Неверное приведение типа
            }
            catch (InvalidCastException)
            {
                throw new UniversityInvalidCastException("Student", "Subject");
            }
        }

        static void TestOutOfMemory()
        {
            try
            {
                // Попытка выделить слишком много памяти
                List<byte[]> hugeList = new List<byte[]>();
                for (int i = 0; i < 1000; i++)
                {
                    hugeList.Add(new byte[100000000]); // 100 MB
                }
            }
            catch (OutOfMemoryException)
            {
                throw new UniversityOutOfMemoryException("создание списка студентов", 100000000L);
            }
        }

        static void TestOverflow()
        {
            try
            {
                int max = int.MaxValue;
                int result = checked(max + 1); // Арифметическое переполнение
            }
            catch (OverflowException)
            {
                throw new UniversityOverflowException("расчет общего количества студентов", int.MaxValue.ToString());
            }
        }

        static void AddInstitute()
        {
            try
            {
                Console.Write("Введите название института: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    throw new UniversityException("Название института не может быть пустым");

                institutes.Add(new Institute { Name = name });
                Console.WriteLine("Институт добавлен");
            }
            catch (UniversityException)
            {
                throw; // Перебрасываем UniversityException без изменений
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при добавлении института", ex);
            }
        }

        static void AddDepartment()
        {
            try
            {
                if (institutes.Count == 0)
                {
                    throw new UniversityException("Нет институтов для добавления кафедры");
                }

                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;

                if (instIndex < 0 || instIndex >= institutes.Count)
                    throw new UniversityIndexOutOfRangeException("institutes", instIndex, institutes.Count - 1);

                Console.Write("Введите название кафедры: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    throw new UniversityException("Название кафедры не может быть пустым");

                institutes[instIndex].Departments.Add(new Department { Name = name });
                Console.WriteLine("Кафедра добавлена");
            }
            catch (UniversityException)
            {
                throw;
            }
            catch (FormatException)
            {
                throw new UniversityException("Неверный формат номера института");
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при добавлении кафедры", ex);
            }
        }

        static void AddGroup()
        {
            try
            {
                if (institutes.Count == 0)
                {
                    throw new UniversityException("Нет институтов");
                }

                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;

                if (instIndex < 0 || instIndex >= institutes.Count)
                    throw new UniversityIndexOutOfRangeException("institutes", instIndex, institutes.Count - 1);

                if (institutes[instIndex].Departments.Count == 0)
                {
                    throw new UniversityException("Нет кафедр");
                }

                Console.WriteLine("Кафедры:");
                for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
                }
                Console.Write("Выберите номер кафедры: ");
                int deptIndex = int.Parse(Console.ReadLine()) - 1;

                if (deptIndex < 0 || deptIndex >= institutes[instIndex].Departments.Count)
                    throw new UniversityIndexOutOfRangeException("departments", deptIndex,
                        institutes[instIndex].Departments.Count - 1);

                Console.Write("Введите название группы: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    throw new UniversityException("Название группы не может быть пустым");

                institutes[instIndex].Departments[deptIndex].Groups.Add(new Group { Name = name });
                Console.WriteLine("Группа добавлена");
            }
            catch (UniversityException)
            {
                throw;
            }
            catch (FormatException)
            {
                throw new UniversityException("Неверный формат ввода номера");
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при добавлении группы", ex);
            }
        }

        static void AddStudent()
        {
            try
            {
                if (institutes.Count == 0)
                {
                    throw new UniversityException("Нет институтов");
                }

                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;

                if (instIndex < 0 || instIndex >= institutes.Count)
                    throw new UniversityIndexOutOfRangeException("institutes", instIndex, institutes.Count - 1);

                if (institutes[instIndex].Departments.Count == 0)
                {
                    throw new UniversityException("Нет кафедр");
                }

                Console.WriteLine("Кафедры:");
                for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
                }
                Console.Write("Выберите номер кафедры: ");
                int deptIndex = int.Parse(Console.ReadLine()) - 1;

                if (deptIndex < 0 || deptIndex >= institutes[instIndex].Departments.Count)
                    throw new UniversityIndexOutOfRangeException("departments", deptIndex,
                        institutes[instIndex].Departments.Count - 1);

                if (institutes[instIndex].Departments[deptIndex].Groups.Count == 0)
                {
                    throw new UniversityException("Нет групп");
                }

                Console.WriteLine("Группы:");
                for (int i = 0; i < institutes[instIndex].Departments[deptIndex].Groups.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[deptIndex].Groups[i].Name}");
                }
                Console.Write("Выберите номер группы: ");
                int grpIndex = int.Parse(Console.ReadLine()) - 1;

                if (grpIndex < 0 || grpIndex >= institutes[instIndex].Departments[deptIndex].Groups.Count)
                    throw new UniversityIndexOutOfRangeException("groups", grpIndex,
                        institutes[instIndex].Departments[deptIndex].Groups.Count - 1);

                Console.Write("Введите фамилию студента: ");
                string lastName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(lastName))
                    throw new UniversityException("Фамилия студента не может быть пустой");

                Console.Write("Введите курс: ");
                int course = int.Parse(Console.ReadLine());

                if (course < 1 || course > 6)
                    throw new UniversityException("Курс должен быть в диапазоне от 1 до 6");

                Student newStudent = new Student(
                    lastName,
                    institutes[instIndex].Departments[deptIndex].Groups[grpIndex].Name,
                    course,
                    institutes[instIndex].Departments[deptIndex].Name,
                    institutes[instIndex].Name
                );

                institutes[instIndex].Departments[deptIndex].Groups[grpIndex].Students.Add(newStudent);
                allStudents.Add(newStudent);
                Console.WriteLine("Студент добавлен");
            }
            catch (UniversityException)
            {
                throw;
            }
            catch (FormatException)
            {
                throw new UniversityException("Неверный формат ввода данных");
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при добавлении студента", ex);
            }
        }

        static void AddSubject()
        {
            try
            {
                if (institutes.Count == 0)
                {
                    throw new UniversityException("Нет институтов");
                }

                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;

                if (instIndex < 0 || instIndex >= institutes.Count)
                    throw new UniversityIndexOutOfRangeException("institutes", instIndex, institutes.Count - 1);

                if (institutes[instIndex].Departments.Count == 0)
                {
                    throw new UniversityException("Нет кафедр");
                }

                Console.WriteLine("Кафедры:");
                for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
                }
                Console.Write("Выберите номер кафедры: ");
                int deptIndex = int.Parse(Console.ReadLine()) - 1;

                if (deptIndex < 0 || deptIndex >= institutes[instIndex].Departments.Count)
                    throw new UniversityIndexOutOfRangeException("departments", deptIndex,
                        institutes[instIndex].Departments.Count - 1);

                Console.Write("Введите название предмета: ");
                string subjectName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(subjectName))
                    throw new UniversityException("Название предмета не может быть пустым");

                Subject newSubject = new Subject(subjectName, institutes[instIndex].Departments[deptIndex].Name);
                institutes[instIndex].Departments[deptIndex].Subjects.Add(newSubject);
                allSubjects.Add(newSubject);
                Console.WriteLine("Предмет добавлен");
            }
            catch (UniversityException)
            {
                throw;
            }
            catch (FormatException)
            {
                throw new UniversityException("Неверный формат ввода номера");
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при добавлении предмета", ex);
            }
        }

        static void ShowAllStudents()
        {
            try
            {
                if (allStudents.Count == 0)
                {
                    Console.WriteLine("Студентов нет");
                    return;
                }
                Console.WriteLine("Список всех студентов:");
                foreach (Student student in allStudents)
                {
                    Console.WriteLine($"{student.Name} | {student.Institute} | {student.Department} | {student.Course} | {student.Group}");
                }
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при отображении списка студентов", ex);
            }
        }

        static void ShowAllDepartmentsWithSubjects()
        {
            try
            {
                if (institutes.Count == 0)
                {
                    Console.WriteLine("Нет институтов");
                    return;
                }

                Console.WriteLine("Список всех кафедр и их предметов:");
                foreach (var institute in institutes)
                {
                    Console.WriteLine($"\nИнститут: {institute.Name}");

                    if (institute.Departments.Count == 0)
                    {
                        Console.WriteLine("  Нет кафедр");
                        continue;
                    }

                    foreach (var department in institute.Departments)
                    {
                        Console.WriteLine($"  Кафедра: {department.Name}");

                        if (department.Subjects.Count == 0)
                        {
                            Console.WriteLine("    Нет предметов");
                        }
                        else
                        {
                            Console.WriteLine("    Предметы:");
                            foreach (var subject in department.Subjects)
                            {
                                Console.WriteLine($"      - {subject.Name}");
                            }
                        }

                        if (department.Groups.Count > 0)
                        {
                            Console.WriteLine("    Группы:");
                            foreach (var group in department.Groups)
                            {
                                Console.WriteLine($"      - {group.Name} (студентов: {group.Students.Count})");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при отображении кафедр и предметов", ex);
            }
        }

        static void SaveToFile()
        {
            try
            {
                Console.Write("Директория файла: ");
                string filename = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(filename))
                    throw new UniversityException("Имя файла не может быть пустым");

                using (StreamWriter writer = new StreamWriter(filename))
                {
                    writer.WriteLine("[Students]");
                    foreach (Student student in allStudents)
                    {
                        writer.WriteLine($"{student.Name};{student.Group};{student.Course};{student.Department};{student.Institute}");
                    }

                    writer.WriteLine("[Subjects]");
                    foreach (Subject subject in allSubjects)
                    {
                        writer.WriteLine($"{subject.Name};{subject.Department}");
                    }
                }
                Console.WriteLine("Данные сохранены");
            }
            catch (IOException ex)
            {
                throw new UniversityException("Ошибка ввода-вывода при сохранении файла", ex);
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при сохранении в файл", ex);
            }
        }

        static void LoadFromFile()
        {
            try
            {
                Console.Write("Директория файла: ");
                string filename = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(filename))
                    throw new UniversityException("Имя файла не может быть пустым");

                if (!File.Exists(filename))
                    throw new UniversityException($"Файл {filename} не существует");

                allStudents.Clear();
                allSubjects.Clear();
                institutes.Clear();

                using (StreamReader reader = new StreamReader(filename))
                {
                    string line;
                    string section = "";

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line == "[Students]")
                        {
                            section = "students";
                            continue;
                        }
                        else if (line == "[Subjects]")
                        {
                            section = "subjects";
                            continue;
                        }

                        if (section == "students" && !string.IsNullOrEmpty(line))
                        {
                            string[] parts = line.Split(';');
                            if (parts.Length != 5)
                                throw new UniversityException("Неверный формат данных студента в файле");

                            Student student = new Student(parts[0], parts[1], int.Parse(parts[2]), parts[3], parts[4]);
                            allStudents.Add(student);

                            Institute institute = institutes.FirstOrDefault(i => i.Name == student.Institute);
                            if (institute == null)
                            {
                                institute = new Institute { Name = student.Institute };
                                institutes.Add(institute);
                            }

                            Department department = institute.Departments.FirstOrDefault(d => d.Name == student.Department);
                            if (department == null)
                            {
                                department = new Department { Name = student.Department };
                                institute.Departments.Add(department);
                            }

                            Group group = department.Groups.FirstOrDefault(g => g.Name == student.Group);
                            if (group == null)
                            {
                                group = new Group { Name = student.Group };
                                department.Groups.Add(group);
                            }

                            group.Students.Add(student);
                        }
                        else if (section == "subjects" && !string.IsNullOrEmpty(line))
                        {
                            string[] parts = line.Split(';');
                            if (parts.Length != 2)
                                throw new UniversityException("Неверный формат данных предмета в файле");

                            Subject subject = new Subject(parts[0], parts[1]);
                            allSubjects.Add(subject);

                            foreach (var institute in institutes)
                            {
                                Department department = institute.Departments.FirstOrDefault(d => d.Name == subject.Department);
                                if (department != null)
                                {
                                    department.Subjects.Add(subject);
                                    break;
                                }
                            }
                        }
                    }
                }
                Console.WriteLine($"Загружено {allStudents.Count} студентов и {allSubjects.Count} предметов");
            }
            catch (FileNotFoundException)
            {
                throw new UniversityException("Файл не найден");
            }
            catch (IOException ex)
            {
                throw new UniversityException("Ошибка ввода-вывода при загрузке файла", ex);
            }
            catch (FormatException)
            {
                throw new UniversityException("Неверный формат данных в файле");
            }
            catch (Exception ex)
            {
                throw new UniversityException("Ошибка при загрузке из файла", ex);
            }
        }
    }
}