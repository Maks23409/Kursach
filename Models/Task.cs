using System;

namespace StudentTaskManager.Models
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public enum TaskType
    {
        Laboratory,
        Homework,
        CoursePaper,
        Essay,
        Practice,
        Exam
    }

    public class StudyTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public TaskType Type { get; set; }
        public Priority Priority { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        public StudyTask(int id, string title, string subject, TaskType type, Priority priority, DateTime deadline)
        {
            Id      = id;
            Title   = title;
            Subject = subject;
            Type    = type;
            Priority  = priority;
            Deadline  = deadline;
            IsCompleted = false;
            CreatedAt   = DateTime.Now;
        }

        public int DaysUntilDeadline => (Deadline.Date - DateTime.Today).Days;

        public bool IsOverdue => !IsCompleted && DaysUntilDeadline < 0;

        public string StatusText
        {
            get
            {
                if (IsCompleted) return "Виконано";
                if (IsOverdue)   return $"Прострочено на {Math.Abs(DaysUntilDeadline)} дн.";
                if (DaysUntilDeadline == 0) return "Сьогодні!";
                return $"{DaysUntilDeadline} дн. залишилось";
            }
        }

        public override string ToString()
        {
            string status = IsCompleted ? "[✓]" : "[ ]";
            return $"{status} [ID:{Id}] {Title} | {Subject} | {TypeToString()} | {PriorityToString()} | Дедлайн: {Deadline:dd.MM.yyyy} ({StatusText})";
        }

        public string TypeToString() => Type switch
        {
            TaskType.Laboratory  => "Лабораторна",
            TaskType.Homework    => "Домашнє завдання",
            TaskType.CoursePaper => "Курсова",
            TaskType.Essay       => "Реферат",
            TaskType.Practice    => "Практична",
            TaskType.Exam        => "Екзамен",
            _ => "Інше"
        };

        public string PriorityToString() => Priority switch
        {
            Priority.High   => "Високий",
            Priority.Medium => "Середній",
            Priority.Low    => "Низький",
            _ => "-"
        };
    }
}
