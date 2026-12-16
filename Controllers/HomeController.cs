using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using StudentTaskPlanner.Data;
using StudentTaskPlanner.Models;
using StudentTaskPlanner.Services;

namespace StudentTaskPlanner.Controllers
{
    // Контролер завдань: список, створення, редагування, видалення.
    public class HomeController : Controller
    {
        private readonly DatabaseManager db;

        public HomeController(DatabaseManager database)
        {
            db = database;
        }

        // Головна сторінка: статистика, фільтр, сортування, таблиця.
        public IActionResult Index(int subjectId = 0, int status = -1, string search = "", string sortBy = "deadline_asc")
        {
            IndexViewModel model = new IndexViewModel();
            model.SubjectId = subjectId;
            model.Status = status;
            model.Search = search ?? "";
            model.SortBy = sortBy ?? "deadline_asc";

            try
            {
                List<StudyTask> allTasks = db.GetAllTasks();
                model.Subjects = db.GetSubjects();

                // Статистика рахується за всіма завданнями (алгоритм 3).
                model.Stats = TaskAlgorithms.CalculateStatistics(allTasks, DateTime.Now);

                // Лінійна фільтрація (алгоритм 1), потім сортування бульбашкою (алгоритм 2).
                List<StudyTask> filtered = TaskAlgorithms.FilterTasks(allTasks, subjectId, status, model.Search);
                model.Tasks = TaskAlgorithms.BubbleSort(filtered, model.SortBy);
            }
            catch (SqliteException ex)
            {
                ViewBag.Error = "Помилка бази даних: " + ex.Message;
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Subjects = db.GetSubjects();
            StudyTask task = new StudyTask();
            task.Deadline = DateTime.Today.AddDays(7).AddHours(18);
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string title, string description, int subjectId, string deadline, int priority, int status)
        {
            StudyTask task = new StudyTask();
            List<string> errors = ReadForm(task, title, description, subjectId, deadline, priority, status);

            if (errors.Count == 0)
            {
                try
                {
                    db.AddTask(task);
                    TempData["Message"] = "Завдання «" + task.Title + "» додано.";
                    return RedirectToAction("Index");
                }
                catch (SqliteException ex)
                {
                    errors.Add("Не вдалося зберегти завдання: " + ex.Message);
                }
            }

            ViewBag.Errors = errors;
            ViewBag.Subjects = db.GetSubjects();
            return View(task);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            StudyTask task = db.GetTaskById(id);
            if (task == null)
            {
                TempData["Error"] = "Завдання з номером " + id + " не знайдено.";
                return RedirectToAction("Index");
            }

            ViewBag.Subjects = db.GetSubjects();
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string title, string description, int subjectId, string deadline, int priority, int status)
        {
            StudyTask task = new StudyTask();
            task.Id = id;
            List<string> errors = ReadForm(task, title, description, subjectId, deadline, priority, status);

            if (errors.Count == 0)
            {
                try
                {
                    if (db.UpdateTask(task))
                    {
                        TempData["Message"] = "Зміни збережено.";
                    }
                    else
                    {
                        TempData["Error"] = "Завдання не знайдено — можливо, його вже видалили.";
                    }
                    return RedirectToAction("Index");
                }
                catch (SqliteException ex)
                {
                    errors.Add("Не вдалося оновити завдання: " + ex.Message);
                }
            }

            ViewBag.Errors = errors;
            ViewBag.Subjects = db.GetSubjects();
            return View(task);
        }

        // Кнопка «Виконано» в таблиці.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkDone(int id)
        {
            if (db.UpdateTaskStatus(id, StudyTaskStatus.Done))
            {
                TempData["Message"] = "Завдання позначено як виконане.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (db.DeleteTask(id))
            {
                TempData["Message"] = "Завдання видалено.";
            }
            else
            {
                TempData["Error"] = "Завдання не знайдено.";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Error()
        {
            return View();
        }

        // Перевіряє дані форми та заповнює об'єкт task.
        // Повертає список повідомлень про помилки (пустий якщо все добре).
        private List<string> ReadForm(StudyTask task, string title, string description, int subjectId,
            string deadline, int priority, int status)
        {
            List<string> errors = new List<string>();

            task.Title = (title ?? "").Trim();
            task.Description = (description ?? "").Trim();
            task.SubjectId = subjectId;

            if (task.Title == "")
            {
                errors.Add("Назва завдання не може бути порожньою.");
            }
            else if (task.Title.Length > 150)
            {
                errors.Add("Назва завдання має бути не довшою за 150 символів.");
            }

            // Перевіряємо що обрана дисципліна дійсно існує в БД.
            bool subjectFound = false;
            foreach (Subject subject in db.GetSubjects())
            {
                if (subject.Id == subjectId)
                {
                    subjectFound = true;
                }
            }
            if (!subjectFound)
            {
                errors.Add("Оберіть дисципліну зі списку.");
            }

            // Поле datetime-local надсилає дату у форматі 2026-11-20T18:00.
            DateTime parsedDeadline;
            if (string.IsNullOrWhiteSpace(deadline))
            {
                errors.Add("Вкажіть дедлайн завдання.");
            }
            else if (!DateTime.TryParse(deadline, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDeadline))
            {
                errors.Add("Дедлайн має некоректний формат дати.");
            }
            else if (parsedDeadline.Year < 2000 || parsedDeadline.Year > 2100)
            {
                errors.Add("Рік дедлайну має бути в межах 2000–2100.");
            }
            else
            {
                task.Deadline = parsedDeadline;
            }

            if (priority < 1 || priority > 3)
            {
                errors.Add("Пріоритет має бути від 1 до 3.");
            }
            else
            {
                task.Priority = (TaskPriority)priority;
            }

            if (status < 0 || status > 2)
            {
                errors.Add("Некоректний статус завдання.");
            }
            else
            {
                task.Status = (StudyTaskStatus)status;
            }

            return errors;
        }
    }
}
