namespace StudentTaskPlanner.Models
{
    // Пріоритет завдання. Числові значення збігаються з тими, що зберігаються в БД.
    public enum TaskPriority
    {
        Low = 1,     // Низький
        Medium = 2,  // Середній
        High = 3     // Високий
    }

    // Статус виконання завдання.
    // Назва StudyTaskStatus обрана, щоб не плутати з System.Threading.Tasks.TaskStatus.
    public enum StudyTaskStatus
    {
        New = 0,         // Нове
        InProgress = 1,  // В процесі
        Done = 2         // Виконано
    }

    // Рівень терміновості, який обчислює алгоритм оцінки дедлайну.
    public enum UrgencyLevel
    {
        OnSchedule,  // За планом
        Urgent,      // Терміново (до 2 днів)
        Overdue,     // Прострочено
        Completed    // Завдання вже виконане
    }
}
