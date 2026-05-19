using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using StudentTaskManager.Models;

namespace StudentTaskManager.Services
{
    public class TaskService
    {
        private List<StudyTask> _tasks = new();
        private int _nextId = 1;
        private readonly string _filePath;

        public TaskService(string filePath = "tasks.json")
        {
            _filePath = filePath;
            Load();
        }

        public StudyTask Add(string title, string subject, TaskType type, Priority priority, DateTime deadline)
        {
            var task = new StudyTask(_nextId++, title, subject, type, priority, deadline);
            _tasks.Add(task);
            Save();
            return task;
        }

        public bool Delete(int id)
        {
            var task = GetById(id);
            if (task == null) return false;
            _tasks.Remove(task);
            Save();
            return true;
        }

        public bool ToggleComplete(int id)
        {
            var task = GetById(id);
            if (task == null) return false;
            task.IsCompleted = !task.IsCompleted;
            Save();
            return true;
        }
        public bool ToggleTask(int id) => ToggleComplete(id);

        public bool Edit(int id, string? title = null, DateTime? deadline = null,
                          Priority? priority = null, string? subject = null)
        {
            var task = GetById(id);
            if (task == null) return false;
            if (title    != null) task.Title    = title;
            if (deadline != null) task.Deadline = deadline.Value;
            if (priority != null) task.Priority = priority.Value;
            if (subject  != null) task.Subject  = subject;
            Save();
            return true;
        }

        public StudyTask? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);


        public List<StudyTask> GetAll() => new(_tasks);

        public List<StudyTask> GetActive()   => _tasks.Where(t => !t.IsCompleted).ToList();
        public List<StudyTask> GetCompleted()=> _tasks.Where(t =>  t.IsCompleted).ToList();
        public List<StudyTask> GetOverdue()  => _tasks.Where(t =>  t.IsOverdue).ToList();
        public List<StudyTask> GetDueSoon(int days = 3)
            => _tasks.Where(t => !t.IsCompleted && t.DaysUntilDeadline >= 0 && t.DaysUntilDeadline <= days).ToList();

        public List<StudyTask> GetBySubject(string subject)
            => _tasks.Where(t => t.Subject.Contains(subject, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<StudyTask> GetByPriority(Priority p)
            => _tasks.Where(t => t.Priority == p).ToList();

        public List<StudyTask> SortByDeadline(IEnumerable<StudyTask>? source = null)
            => (source ?? _tasks).OrderBy(t => t.Deadline).ToList();

        public List<StudyTask> SortByPriority(IEnumerable<StudyTask>? source = null)
            => (source ?? _tasks).OrderByDescending(t => t.Priority).ToList();

        public TaskStats GetStats()
        {
            return new TaskStats
            {
                Total     = _tasks.Count,
                Completed = _tasks.Count(t =>  t.IsCompleted),
                Active    = _tasks.Count(t => !t.IsCompleted),
                Overdue   = _tasks.Count(t =>  t.IsOverdue),
                DueSoon   = GetDueSoon().Count
            };
        }


        private void Save()
        {
            var dto = _tasks.Select(t => new TaskDto
            {
                Id          = t.Id,
                Title       = t.Title,
                Subject     = t.Subject,
                Type        = (int)t.Type,
                Priority    = (int)t.Priority,
                Deadline    = t.Deadline,
                IsCompleted = t.IsCompleted,
                CreatedAt   = t.CreatedAt
            }).ToList();

            var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        private void Load()
        {
            if (!File.Exists(_filePath)) return;
            try
            {
                var json = File.ReadAllText(_filePath);
                var dto  = JsonSerializer.Deserialize<List<TaskDto>>(json);
                if (dto == null) return;

                _tasks = dto.Select(d => new StudyTask(d.Id, d.Title, d.Subject,
                    (TaskType)d.Type, (Priority)d.Priority, d.Deadline)
                {
                    IsCompleted = d.IsCompleted,
                    CreatedAt   = d.CreatedAt
                }).ToList();

                _nextId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
            }
            catch
            {
                Console.WriteLine("[!] Помилка завантаження файлу. Починаємо з чистого списку.");
            }
        }

        private class TaskDto
        {
            public int      Id          { get; set; }
            public string   Title       { get; set; } = "";
            public string   Subject     { get; set; } = "";
            public int      Type        { get; set; }
            public int      Priority    { get; set; }
            public DateTime Deadline    { get; set; }
            public bool     IsCompleted { get; set; }
            public DateTime CreatedAt   { get; set; }
        }
    }

    public class TaskStats
    {
        public int Total     { get; set; }
        public int Completed { get; set; }
        public int Active    { get; set; }
        public int Overdue   { get; set; }
        public int DueSoon   { get; set; }
        public double CompletionRate => Total == 0 ? 0 : Math.Round((double)Completed / Total * 100, 1);
    }
}
