using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AllTasksSolution
{
    public class NumberAnalyzer
    {
        // Задание 1
        public int CountUniqueValues(string filePath)
        {
            Console.WriteLine($"\nЗадание 1");

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не найден!");
                return 0;
            }

            try
            {
                var numbers = ReadNumbersFromFile(filePath);

                int uniqueCount = numbers.AsParallel()
                    .Distinct()
                    .Count();

                Console.WriteLine($"Всего чисел: {numbers.Count}");
                Console.WriteLine($"Уникальных чисел: {uniqueCount}");

                return uniqueCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return 0;
            }
        }

        // Задание 2.1
        public (int maxLength, List<int> sequence) FindLongestIncreasingSequence(string filePath)
        {
            Console.WriteLine($"\nЗадание 2.1");

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не найден!");
                return (0, new List<int>());
            }

            try
            {
                var numbers = ReadNumbersFromFile(filePath);
                Console.WriteLine($"Числа из файла: {string.Join(" ", numbers)}");

                if (numbers.Count == 0)
                    return (0, new List<int>());

                List<int> maxSequence = new List<int>();
                int maxLength = 0;
                object lockObject = new object();

                Parallel.For(0, numbers.Count, i =>
                {
                    List<int> currentSequence = new List<int> { numbers[i] };

                    for (int j = i + 1; j < numbers.Count; j++)
                    {
                        if (numbers[j] > currentSequence.Last())
                        {
                            currentSequence.Add(numbers[j]);
                        }
                        else
                        {
                            break;
                        }
                    }

                    lock (lockObject)
                    {
                        if (currentSequence.Count > maxLength)
                        {
                            maxLength = currentSequence.Count;
                            maxSequence = new List<int>(currentSequence);
                        }
                    }
                });

                Console.WriteLine($"Максимальная длина возрастающей последовательности: {maxLength}");
                Console.WriteLine($"Последовательность: {string.Join(" ", maxSequence)}");

                return (maxLength, maxSequence);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return (0, new List<int>());
            }
        }

        // Задание 2.2
        public (int maxLength, List<int> sequence) FindLongestPositiveSequence(string filePath)
        {
            Console.WriteLine($"\nЗадание 2.2");

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не найден!");
                return (0, new List<int>());
            }

            try
            {
                var numbers = ReadNumbersFromFile(filePath);
                Console.WriteLine($"Числа из файла: {string.Join(" ", numbers)}");

                if (numbers.Count == 0)
                    return (0, new List<int>());

                List<int> maxSequence = new List<int>();
                int maxLength = 0;
                object lockObject = new object();

                Parallel.For(0, numbers.Count, i =>
                {
                    List<int> currentSequence = new List<int>();

                    for (int j = i; j < numbers.Count; j++)
                    {
                        if (numbers[j] > 0)
                        {
                            currentSequence.Add(numbers[j]);
                        }
                        else
                        {
                            break;
                        }
                    }

                    lock (lockObject)
                    {
                        if (currentSequence.Count > maxLength)
                        {
                            maxLength = currentSequence.Count;
                            maxSequence = new List<int>(currentSequence);
                        }
                    }
                });

                Console.WriteLine($"Максимальная длина положительной последовательности: {maxLength}");
                Console.WriteLine($"Последовательность: {string.Join(" ", maxSequence)}");

                return (maxLength, maxSequence);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return (0, new List<int>());
            }
        }

        private List<int> ReadNumbersFromFile(string filePath)
        {
            string content = File.ReadAllText(filePath);

            var numbers = content.Split(
                new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries)
                .Select(s =>
                {
                    if (int.TryParse(s, out int result))
                        return result;
                    throw new FormatException($"Неверный формат числа: '{s}'");
                })
                .ToList();

            return numbers;
        }
    }

    // Задание 3
    public class Resume
    {
        public string FileName { get; set; }
        public string Name { get; set; }
        public int ExperienceYears { get; set; }
        public string City { get; set; }
        public decimal SalaryExpectation { get; set; }

        public override string ToString()
        {
            return $"{Name}, {ExperienceYears} лет опыта, {City}, зарплата: {SalaryExpectation:C}";
        }

        public static Resume ParseFromFile(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);

                if (lines.Length < 4)
                    throw new FormatException($"Файл {Path.GetFileName(filePath)} имеет неверный формат");

                return new Resume
                {
                    FileName = Path.GetFileName(filePath),
                    Name = lines[0].Trim(),
                    ExperienceYears = int.Parse(lines[1].Trim()),
                    City = lines[2].Trim(),
                    SalaryExpectation = decimal.Parse(lines[3].Trim())
                };
            }
            catch (Exception ex)
            {
                throw new FormatException($"Ошибка при чтении файла {Path.GetFileName(filePath)}: {ex.Message}");
            }
        }
    }

    public class ResumeAnalyzer
    {
        private List<Resume> resumes = new List<Resume>();

        public async Task LoadSingleResumeAsync(string filePath)
        {
            try
            {
                var resume = await Task.Run(() => Resume.ParseFromFile(filePath));
                lock (resumes)
                {
                    resumes.Add(resume);
                }
                Console.WriteLine($"Загружено резюме: {resume.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке {Path.GetFileName(filePath)}: {ex.Message}");
            }
        }
        public async Task LoadMultipleResumesAsync(string[] filePaths)
        {
            Console.WriteLine($"\nНачата загрузка {filePaths.Length} резюме...");
            var stopwatch = Stopwatch.StartNew();

            var tasks = filePaths.Select(filePath => LoadSingleResumeAsync(filePath));
            await Task.WhenAll(tasks);

            stopwatch.Stop();
            Console.WriteLine($"Загрузка завершена за {stopwatch.ElapsedMilliseconds} мс");
        }

        public async Task LoadAllResumesFromFolderAsync(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine($"Папка {folderPath} не найдена!");
                return;
            }

            var files = Directory.GetFiles(folderPath, "*.txt");

            if (files.Length == 0)
            {
                Console.WriteLine($"В папке {folderPath} не найдены .txt файлы");
                return;
            }

            await LoadMultipleResumesAsync(files);
        }

        public void GenerateReports()
        {
            Console.WriteLine("\nЗадание 3");

            if (resumes.Count == 0)
            {
                Console.WriteLine("Нет загруженных резюме для анализа.");
                return;
            }

            Console.WriteLine($"\nВсего загружено резюме: {resumes.Count}");

            var mostExperienced = resumes.AsParallel()
                .OrderByDescending(r => r.ExperienceYears)
                .FirstOrDefault();

            Console.WriteLine($"\n1. Самый опытный кандидат:");
            Console.WriteLine($"   {mostExperienced}");

            var leastExperienced = resumes.AsParallel()
                .OrderBy(r => r.ExperienceYears)
                .FirstOrDefault();

            Console.WriteLine($"\n2. Самый неопытный кандидат:");
            Console.WriteLine($"   {leastExperienced}");

            Console.WriteLine($"\n3. Кандидаты из одного города:");
            var candidatesByCity = resumes.AsParallel()
                .GroupBy(r => r.City)
                .Where(g => g.Count() > 1)
                .OrderByDescending(g => g.Count())
                .ToList();

            if (candidatesByCity.Any())
            {
                foreach (var cityGroup in candidatesByCity)
                {
                    Console.WriteLine($"\n   Город: {cityGroup.Key} ({cityGroup.Count()} кандидатов):");
                    foreach (var candidate in cityGroup)
                    {
                        Console.WriteLine($"     - {candidate.Name} ({candidate.ExperienceYears} лет опыта)");
                    }
                }
            }
            else
            {
                Console.WriteLine("   Нет городов с несколькими кандидатами.");
            }

            var lowestSalary = resumes.AsParallel()
                .OrderBy(r => r.SalaryExpectation)
                .FirstOrDefault();

            Console.WriteLine($"\n4. Кандидат с самыми низкими зарплатными требованиями:");
            Console.WriteLine($"   {lowestSalary}");

            var highestSalary = resumes.AsParallel()
                .OrderByDescending(r => r.SalaryExpectation)
                .FirstOrDefault();

            Console.WriteLine($"\n5. Кандидат с самыми высокими зарплатными требованиями:");
            Console.WriteLine($"   {highestSalary}");
        }

        public void ClearResumes()
        {
            resumes.Clear();
            Console.WriteLine("Список резюме очищен.");
        }

        public void ShowAllResumes()
        {
            Console.WriteLine("\nВсе загруженные резюме");

            if (resumes.Count == 0)
            {
                Console.WriteLine("Нет загруженных резюме.");
                return;
            }

            foreach (var resume in resumes)
            {
                Console.WriteLine($"- {resume}");
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("1. Подсчет уникальных значений (PLINQ)");
            Console.WriteLine("2. Поиск максимальной возрастающей последовательности (PLINQ)");
            Console.WriteLine("3. Поиск максимальной положительной последовательности (PLINQ)");
            Console.WriteLine("4. Анализ резюме (параллельная обработка)");

            var numberAnalyzer = new NumberAnalyzer();
            var resumeAnalyzer = new ResumeAnalyzer();

            string numbersFilePath = "numbers.txt";
            string resumesFolderPath = "Resumes";

            // Задания 1 и 2
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("Задания 1 и 2");
            Console.WriteLine(new string('=', 50));

            CreateSampleNumbersFile(numbersFilePath);

            // Задание 1
            numberAnalyzer.CountUniqueValues(numbersFilePath);

            // Задание 2.1
            numberAnalyzer.FindLongestIncreasingSequence(numbersFilePath);

            // Задание 2.2
            numberAnalyzer.FindLongestPositiveSequence(numbersFilePath);

            // Задание 3
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("Задание 3");
            Console.WriteLine(new string('=', 50));

            CreateSampleResumeFiles(resumesFolderPath);

            await resumeAnalyzer.LoadAllResumesFromFolderAsync(resumesFolderPath);

            resumeAnalyzer.ShowAllResumes();

            resumeAnalyzer.GenerateReports();

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("\n--- Тест загрузки одного резюме ---");
            string singleResumePath = Path.Combine(resumesFolderPath, "resume1.txt");
            if (File.Exists(singleResumePath))
            {
                await resumeAnalyzer.LoadSingleResumeAsync(singleResumePath);
            }

            Console.WriteLine("\n--- Тест загрузки нескольких резюме ---");
            var specificFiles = Directory.GetFiles(resumesFolderPath).Take(2).ToArray();
            await resumeAnalyzer.LoadMultipleResumesAsync(specificFiles);

            Console.WriteLine("\n--- Финальные отчеты после дополнительной загрузки ---");
            resumeAnalyzer.GenerateReports();

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void CreateSampleNumbersFile(string filePath)
        {
            try
            {
                string numbers = "1 2 8 -1 4 2 7 9 15 5";
                File.WriteAllText(filePath, numbers);
                Console.WriteLine($"Создан текстовый файл с числами: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании файла с числами: {ex.Message}");
            }
        }

        static void CreateSampleResumeFiles(string folderPath)
        {
            try
            {
                Directory.CreateDirectory(folderPath);

                var sampleResumes = new[]
                {
                    ("Иван Иванов", "5", "Москва", "100000"),
                    ("Петр Петров", "3", "Санкт-Петербург", "80000"),
                    ("Анна Сидорова", "7", "Москва", "120000"),
                    ("Мария Кузнецова", "2", "Москва", "70000"),
                    ("Алексей Смирнов", "10", "Казань", "150000"),
                    ("Елена Попова", "1", "Новосибирск", "60000"),
                    ("Дмитрий Васильев", "4", "Москва", "95000"),
                    ("Ольга Николаева", "6", "Екатеринбург", "110000")
                };

                for (int i = 0; i < sampleResumes.Length; i++)
                {
                    var (name, exp, city, salary) = sampleResumes[i];
                    string content = $"{name}\n{exp}\n{city}\n{salary}";
                    string filePath = Path.Combine(folderPath, $"resume{i + 1}.txt");
                    File.WriteAllText(filePath, content);
                }

                Console.WriteLine($"Создано {sampleResumes.Length} тестовых резюме в папке: {folderPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании тестовых резюме: {ex.Message}");
            }
        }
    }
}