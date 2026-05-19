using System;
using System.Collections.Generic;
using StudentTaskManager.Models;
using StudentTaskManager.Services;

namespace StudentTaskManager.UI
{
    public static class ConsoleUI
    {
        private static readonly TaskService _service = new TaskService();

        public static void Run()
        {
            PrintHeader();
            while (true)
            {
                PrintMenu();
                var choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": AddTask();        break;
                    case "2": ListTasks();      break;
                    case "3": FilterMenu();     break;
                    case "4": ToggleTask();     break;
                    case "5": EditTask();       break;
                    case "6": DeleteTask();     break;
                    case "7": ShowStats();      break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  До побачення! Успіхів у навчанні!\n");
                        Console.ResetColor();
                        return;
                    default:
                        Warn("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        private static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ╔════════════════════════════════════════════╗");
            Console.WriteLine("  ║   СИСТЕМА УПРАВЛІННЯ НАВЧАЛЬНИМИ ЗАВДАННЯМИ ║");
            Console.WriteLine("  ╚════════════════════════════════════════════╝\n");
            Console.ResetColor();
        }

        private static void PrintMenu()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ┌─ МЕНЮ ─────────────────────────────┐");
            Console.WriteLine("  │  1. Додати завдання                 │");
            Console.WriteLine("  │  2. Переглянути всі завдання        │");
            Console.WriteLine("  │  3. Фільтрувати / Сортувати         │");
            Console.WriteLine("  │  4. Позначити виконаним             │");
            Console.WriteLine("  │  5. Редагувати завдання             │");
            Console.WriteLine("  │  6. Видалити завдання               │");
            Console.WriteLine("  │  7. Статистика                      │");
            Console.WriteLine("  │  0. Вийти                           │");
            Console.WriteLine("  └─────────────────────────────────────┘");
            Console.ResetColor();
            Console.Write("  Ваш вибір: ");
        }

        private static void AddTask()
        {
            Section("ДОДАТИ ЗАВДАННЯ");

            string title = Prompt("Назва завдання");
            if (string.IsNullOrWhiteSpace(title)) { Warn("Назва не може бути порожньою."); return; }

            string subject = Prompt("Предмет");

            Console.WriteLine("  Тип роботи:");
            foreach (TaskType t in Enum.GetValues<TaskType>())
                Console.WriteLine($"    {(int)t + 1}. {TaskTypeLabel(t)}");
            Console.Write("  Виберіть: ");
            int typeIdx = int.TryParse(Console.ReadLine(), out int ti) ? ti - 1 : 0;
            TaskType type = (TaskType)Math.Clamp(typeIdx, 0, 5);

            Console.WriteLine("  Пріоритет:  1. Низький   2. Середній   3. Високий");
            Console.Write("  Виберіть: ");
            Priority priority = int.TryParse(Console.ReadLine(), out int pi) ? (Priority)Math.Clamp(pi - 1, 0, 2) : Priority.Medium;

            Console.Write("  Дедлайн (дд.мм.рррр): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime deadline))
            {
                Warn("Невірний формат дати. Завдання не додано.");
                return;
            }

            var task = _service.Add(title, subject, type, priority, deadline);
            Success($"Завдання \"{task.Title}\" додано! (ID: {task.Id})");
        }


        private static void ListTasks()
        {
            Section("ВСІ ЗАВДАННЯ");
            PrintTaskList(_service.SortByPriority());
        }

        private static void FilterMenu()
        {
            Section("ФІЛЬТРИ");
            Console.WriteLine("  1. Активні");
            Console.WriteLine("  2. Виконані");
            Console.WriteLine("  3. Прострочені");
            Console.WriteLine("  4. Дедлайн найближчі 3 дні");
            Console.WriteLine("  5. За предметом");
            Console.WriteLine("  6. За пріоритетом");
            Console.WriteLine("  7. Сортувати за дедлайном");
            Console.Write("  Вибір: ");

            var tasks = Console.ReadLine() switch
            {
                "1" => _service.GetActive(),
                "2" => _service.GetCompleted(),
                "3" => _service.GetOverdue(),
                "4" => _service.GetDueSoon(),
                "5" => BySubject(),
                "6" => ByPriority(),
                "7" => _service.SortByDeadline(),
                _   => null
            };

            if (tasks != null) PrintTaskList(tasks);
        }

        private static List<StudyTask> BySubject()
        {
            Console.Write("  Предмет: ");
            return _service.GetBySubject(Console.ReadLine() ?? "");
        }

        private static List<StudyTask> ByPriority()
        {
            Console.WriteLine("  1. Низький   2. Середній   3. Високий");
            Console.Write("  Вибір: ");
            Priority p = int.TryParse(Console.ReadLine(), out int pi) ? (Priority)Math.Clamp(pi - 1, 0, 2) : Priority.Medium;
            return _service.GetByPriority(p);
        }


        private static void ToggleTask()
        {
            Section("ПОЗНАЧИТИ ВИКОНАНИМ / СКАСУВАТИ");
            int id = ReadId();
            if (_service.ToggleTask(id))
            {
                var t = _service.GetById(id)!;
                Success($"Завдання \"{t.Title}\" → {(t.IsCompleted ? "Виконано ✓" : "Активне")}");
            }
            else Warn("Завдання не знайдено.");
        }

        private static void EditTask()
        {
            Section("РЕДАГУВАТИ ЗАВДАННЯ");
            int id = ReadId();
            var task = _service.GetById(id);
            if (task == null) { Warn("Завдання не знайдено."); return; }

            Console.WriteLine($"  Поточна назва: {task.Title}");
            Console.Write("  Нова назва (Enter = без змін): ");
            string? newTitle = Console.ReadLine();

            Console.Write("  Новий дедлайн дд.мм.рррр (Enter = без змін): ");
            DateTime? newDeadline = null;
            string? dl = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dl) && DateTime.TryParse(dl, out DateTime pd)) newDeadline = pd;

            Console.WriteLine("  Пріоритет:  1. Низький   2. Середній   3. Високий  (Enter = без змін)");
            Console.Write("  Вибір: ");
            Priority? newPriority = null;
            if (int.TryParse(Console.ReadLine(), out int pp)) newPriority = (Priority)Math.Clamp(pp - 1, 0, 2);

            _service.Edit(id,
                string.IsNullOrWhiteSpace(newTitle) ? null : newTitle,
                newDeadline, newPriority);
            Success("Завдання оновлено!");
        }

        private static void DeleteTask()
        {
            Section("ВИДАЛИТИ ЗАВДАННЯ");
            int id = ReadId();
            var task = _service.GetById(id);
            if (task == null) { Warn("Завдання не знайдено."); return; }
            Console.Write($"  Видалити \"{task.Title}\"? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                _service.Delete(id);
                Success("Завдання видалено.");
            }
        }


        private static void ShowStats()
        {
            Section("СТАТИСТИКА");
            var s = _service.GetStats();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Всього завдань    : {s.Total}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  Виконано          : {s.Completed}  ({s.CompletionRate}%)");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  Активні           : {s.Active}");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"  Незабаром (3 дні) : {s.DueSoon}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Прострочені       : {s.Overdue}");
            Console.ResetColor();
            Console.WriteLine();
        }


        private static void PrintTaskList(List<StudyTask> tasks)
        {
            if (tasks.Count == 0) { Warn("Список порожній."); return; }
            Console.WriteLine($"  Знайдено: {tasks.Count} завдань\n");
            foreach (var t in tasks)
            {
                Console.ForegroundColor = t.IsCompleted ? ConsoleColor.DarkGray
                    : t.IsOverdue         ? ConsoleColor.Red
                    : t.Priority == Priority.High ? ConsoleColor.Yellow
                    : ConsoleColor.White;
                Console.WriteLine("  " + t);
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        private static string Prompt(string label)
        {
            Console.Write($"  {label}: ");
            return Console.ReadLine() ?? "";
        }

        private static int ReadId()
        {
            Console.Write("  ID завдання: ");
            return int.TryParse(Console.ReadLine(), out int id) ? id : -1;
        }

        private static void Section(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ── {title} ──────────────────────────────");
            Console.ResetColor();
        }

        private static void Success(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ {msg}");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void Warn(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ! {msg}");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static string TaskTypeLabel(TaskType t) => t switch
        {
            TaskType.Laboratory  => "Лабораторна",
            TaskType.Homework    => "Домашнє завдання",
            TaskType.CoursePaper => "Курсова",
            TaskType.Essay       => "Реферат",
            TaskType.Practice    => "Практична",
            TaskType.Exam        => "Екзамен",
            _ => "Інше"
        };
    }
}
