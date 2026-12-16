using StudentTaskPlanner.Models;

namespace StudentTaskPlanner.Services
{
    // Прості алгоритми обробки списку завдань.
    // Усі методи написані звичайними циклами for / foreach без LINQ,
    // щоб було видно кожен крок алгоритму.
    public static class TaskAlgorithms
    {
        // Кількість годин, за яку дедлайн вважається терміновим (2 доби).
        public const int UrgentHours = 48;

        // ---------------------------------------------------------------
        // АЛГОРИТМ 1. Лінійний пошук та фільтрація. Складність O(n).
        // subjectId = 0  -> усі предмети;
        // status    = -1 -> усі статуси;
        // search    = "" -> без текстового пошуку.
        // ---------------------------------------------------------------
        public static List<StudyTask> FilterTasks(List<StudyTask> tasks, int subjectId, int status, string search)
        {
            List<StudyTask> result = new List<StudyTask>();

            // Підготуємо рядок пошуку один раз а не на кожній ітераціі.
            string searchText = "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                searchText = search.Trim().ToLower();
            }

            // Переглядаємо кожне завдання рівно один раз.
            foreach (StudyTask task in tasks)
            {
                // Умова 1: збіг предмета.
                if (subjectId != 0 && task.SubjectId != subjectId)
                {
                    continue;
                }

                // Умова 2: збіг статусу.
                if (status != -1 && (int)task.Status != status)
                {
                    continue;
                }

                // Умова 3: назва містить шуканий текст (без урахування регістру).
                if (searchText != "" && !task.Title.ToLower().Contains(searchText))
                {
                    continue;
                }

                // Завдання пройшло всі перевірки.
                result.Add(task);
            }

            return result;
        }

        // ---------------------------------------------------------------
        // АЛГОРИТМ 2. Сортування бульбашкою (Bubble Sort). Складність O(n^2).
        // sortBy: "deadline_asc", "deadline_desc", "priority_desc", "priority_asc".
        // Вихідний список не змінюється — сортуємо його копію.
        // ---------------------------------------------------------------
        public static List<StudyTask> BubbleSort(List<StudyTask> tasks, string sortBy)
        {
            // Робимо копію списку, щоб не змінювати порядок в оригіналі.
            List<StudyTask> sorted = new List<StudyTask>();
            foreach (StudyTask task in tasks)
            {
                sorted.Add(task);
            }

            int n = sorted.Count;

            // Зовнішній цикл: після кожного проходу найбільший елемент
            // "спливає" в кінець, тому наступний прохід коротший на 1.
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                // Внутрішній цикл: порівнюємо сусідні елементи.
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (ShouldSwap(sorted[j], sorted[j + 1], sortBy))
                    {
                        // Обмін через тимчасову змінну.
                        StudyTask temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                        swapped = true;
                    }
                }

                // Якщо за прохід небуло обмінів - список уже впорядкований.
                if (!swapped)
                {
                    break;
                }
            }

            return sorted;
        }

        // Повертає true, якщо елемент a має стояти ПІСЛЯ елемента b.
        private static bool ShouldSwap(StudyTask a, StudyTask b, string sortBy)
        {
            switch (sortBy)
            {
                case "deadline_desc":
                    return a.Deadline < b.Deadline;
                case "priority_desc":
                    return (int)a.Priority < (int)b.Priority;
                case "priority_asc":
                    return (int)a.Priority > (int)b.Priority;
                default: // "deadline_asc"
                    return a.Deadline > b.Deadline;
            }
        }

        // ---------------------------------------------------------------
        // АЛГОРИТМ 3. Визначення терміновості дедлайну для одного завдання.
        // ---------------------------------------------------------------
        public static UrgencyLevel GetUrgency(StudyTask task, DateTime now)
        {
            // Виконане завдання вже не може бути простроченим.
            if (task.Status == StudyTaskStatus.Done)
            {
                return UrgencyLevel.Completed;
            }

            // Різниця між дедлайном і поточним моментом.
            TimeSpan left = task.Deadline - now;

            if (left.TotalHours < 0)
            {
                return UrgencyLevel.Overdue;
            }
            else if (left.TotalHours <= UrgentHours)
            {
                return UrgencyLevel.Urgent;
            }
            else
            {
                return UrgencyLevel.OnSchedule;
            }
        }

        // АЛГОРИТМ 3 (продовження). Один прохід по списку: для кожного завдання
        // визначаемо терміновість і одночасно рахуєм лічильники статистики.
        public static TaskStatistics CalculateStatistics(List<StudyTask> tasks, DateTime now)
        {
            TaskStatistics stats = new TaskStatistics();

            foreach (StudyTask task in tasks)
            {
                task.Urgency = GetUrgency(task, now);
                stats.Total++;

                if (task.Status == StudyTaskStatus.Done)
                {
                    stats.Done++;
                }
                else if (task.Status == StudyTaskStatus.InProgress)
                {
                    stats.InProgress++;
                }
                else
                {
                    stats.New++;
                }

                if (task.Urgency == UrgencyLevel.Overdue)
                {
                    stats.Overdue++;
                }
                else if (task.Urgency == UrgencyLevel.Urgent)
                {
                    stats.Urgent++;
                }
            }

            // Захист від ділення на нуль коли список порожній.
            if (stats.Total > 0)
            {
                stats.DonePercent = Math.Round(stats.Done * 100.0 / stats.Total, 1);
            }
            else
            {
                stats.DonePercent = 0;
            }

            return stats;
        }
    }
}
