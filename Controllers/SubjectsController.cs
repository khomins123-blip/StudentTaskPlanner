using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using StudentTaskPlanner.Data;

namespace StudentTaskPlanner.Controllers
{
    // Керування списком навчальних дисциплін.
    public class SubjectsController : Controller
    {
        private readonly DatabaseManager db;

        public SubjectsController(DatabaseManager database)
        {
            db = database;
        }

        public IActionResult Index()
        {
            // Дані приходять у вигляді DataTable (від'єднаний режим ADO.NET).
            DataTable table = db.GetSubjectsTable();
            return View(table);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(string name, string teacher)
        {
            name = (name ?? "").Trim();
            teacher = (teacher ?? "").Trim();

            if (name == "")
            {
                TempData["Error"] = "Назва дисципліни не може бути порожньою.";
            }
            else if (name.Length > 100)
            {
                TempData["Error"] = "Назва дисципліни має бути не довшою за 100 символів.";
            }
            else
            {
                try
                {
                    db.AddSubject(name, teacher);
                    TempData["Message"] = "Дисципліну «" + name + "» додано.";
                }
                catch (SqliteException ex)
                {
                    TempData["Error"] = "Помилка бази даних: " + ex.Message;
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            // Не можна видаляти дисципліну якщо на неї посилаються завдання.
            int taskCount = db.CountTasksForSubject(id);
            if (taskCount > 0)
            {
                TempData["Error"] = "Неможливо видалити дисципліну: до неї прив'язано завдань — " + taskCount + ".";
                return RedirectToAction("Index");
            }

            try
            {
                if (db.DeleteSubject(id))
                {
                    TempData["Message"] = "Дисципліну видалено.";
                }
            }
            catch (SqliteException ex)
            {
                TempData["Error"] = "Помилка бази даних: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
