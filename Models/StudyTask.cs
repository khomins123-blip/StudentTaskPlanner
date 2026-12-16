namespace StudentTaskPlanner.Models
{
    // Навчальне завдання студента (рядок таблиці Tasks).
    public class StudyTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int SubjectId { get; set; }

        // Назва предмету не зберігається в Tasks, її отримуемо через JOIN.
        public string SubjectName { get; set; }

        public DateTime Deadline { get; set; }
        public TaskPriority Priority { get; set; }
        public StudyTaskStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // Обчислюється алгоритмом TaskAlgorithms.GetUrgency, у БД не зберігається.
        public UrgencyLevel Urgency { get; set; }

        public StudyTask()
        {
            Title = "";
            Description = "";
            SubjectName = "";
            Deadline = DateTime.Now.AddDays(7);
            Priority = TaskPriority.Medium;
            Status = StudyTaskStatus.New;
            CreatedAt = DateTime.Now;
        }

        // Текстове представлення пріоритету для веб-інтерфейсу.
        public string GetPriorityText()
        {
            switch (Priority)
            {
                case TaskPriority.Low: return "Низький";
                case TaskPriority.Medium: return "Середній";
                case TaskPriority.High: return "Високий";
                default: return "Невідомо";
            }
        }

        // Текстове представлення статусу.
        public string GetStatusText()
        {
            switch (Status)
            {
                case StudyTaskStatus.New: return "Нове";
                case StudyTaskStatus.InProgress: return "В процесі";
                case StudyTaskStatus.Done: return "Виконано";
                default: return "Невідомо";
            }
        }

        // Текстове представлення терміновості.
        public string GetUrgencyText()
        {
            switch (Urgency)
            {
                case UrgencyLevel.Overdue: return "Прострочено";
                case UrgencyLevel.Urgent: return "Терміново (до 2 днів)";
                case UrgencyLevel.Completed: return "Завершено";
                default: return "За планом";
            }
        }
    }
}
