using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using StudentTaskPlanner.Models;

namespace StudentTaskPlanner.Data
{
    // Клас для роботи з базою даних через чистий ADO.NET.
    // Кожен метод відкриває зєднання виконує одну команду і закриває його (using).
    public class DatabaseManager
    {
        // Формат, у якому дати зберігаються в БД (ISO-8601).
        public const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

        private readonly string connectionString;

        public DatabaseManager(string databasePath)
        {
            connectionString = "Data Source=" + databasePath;
        }

        // Перетворює дату в рядок ISO-8601 незалежно від мовних налаштувань Windows.
        public static string ToDbDate(DateTime value)
        {
            return value.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        // Створює та відкриває нове з'єднання з БД.
        public SqliteConnection OpenConnection()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            // У SQLite перевірку зовнішніх ключів треба вмикати для кожного з'єднання.
            SqliteCommand pragma = new SqliteCommand("PRAGMA foreign_keys = ON;", connection);
            pragma.ExecuteNonQuery();

            return connection;
        }

        // ======================= ЗАВДАННЯ (Tasks) =======================

        private const string SelectTasksSql =
            "SELECT t.Id, t.Title, t.Description, t.SubjectId, s.Name, " +
            "       t.Deadline, t.Priority, t.Status, t.CreatedAt " +
            "FROM Tasks t INNER JOIN Subjects s ON s.Id = t.SubjectId ";

        // Читає всі завдання через SqliteDataReader (приєднаний режим).
        public List<StudyTask> GetAllTasks()
        {
            List<StudyTask> tasks = new List<StudyTask>();

            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand(SelectTasksSql + "ORDER BY t.Id;", connection);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    // Read() переходить до наступного рядка поки рядки є.
                    while (reader.Read())
                    {
                        tasks.Add(ReadTask(reader));
                    }
                }
            }

            return tasks;
        }

        // Повертає одне завдання за ідентифікатором або null.
        public StudyTask GetTaskById(int id)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand(SelectTasksSql + "WHERE t.Id = @id;", connection);
                command.Parameters.AddWithValue("@id", id);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadTask(reader);
                    }
                }
            }

            return null;
        }

        // Додає нове завдання. Усі значення передаються як параметри @...,
        // тому текст користувача ніколи не стає частиною SQL-коду.
        public int AddTask(StudyTask task)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                string sql =
                    "INSERT INTO Tasks (Title, Description, SubjectId, Deadline, Priority, Status, CreatedAt) " +
                    "VALUES (@title, @description, @subjectId, @deadline, @priority, @status, @createdAt); " +
                    "SELECT last_insert_rowid();";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@title", task.Title);
                command.Parameters.AddWithValue("@description", task.Description ?? "");
                command.Parameters.AddWithValue("@subjectId", task.SubjectId);
                command.Parameters.AddWithValue("@deadline", ToDbDate(task.Deadline));
                command.Parameters.AddWithValue("@priority", (int)task.Priority);
                command.Parameters.AddWithValue("@status", (int)task.Status);
                command.Parameters.AddWithValue("@createdAt", ToDbDate(DateTime.Now));

                // ExecuteScalar повертає перше значення першого рядка - тобто новий Id
                object newId = command.ExecuteScalar();
                return Convert.ToInt32(newId);
            }
        }

        // Оновлює всі поля існуючого завданя.
        public bool UpdateTask(StudyTask task)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                string sql =
                    "UPDATE Tasks SET Title = @title, Description = @description, SubjectId = @subjectId, " +
                    "Deadline = @deadline, Priority = @priority, Status = @status WHERE Id = @id;";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@title", task.Title);
                command.Parameters.AddWithValue("@description", task.Description ?? "");
                command.Parameters.AddWithValue("@subjectId", task.SubjectId);
                command.Parameters.AddWithValue("@deadline", ToDbDate(task.Deadline));
                command.Parameters.AddWithValue("@priority", (int)task.Priority);
                command.Parameters.AddWithValue("@status", (int)task.Status);
                command.Parameters.AddWithValue("@id", task.Id);

                // ExecuteNonQuery повертає кількість змінених рядків.
                return command.ExecuteNonQuery() == 1;
            }
        }

        // Швидка зміна лише статусу завдання (кнопка «Виконано»).
        public bool UpdateTaskStatus(int id, StudyTaskStatus status)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand("UPDATE Tasks SET Status = @status WHERE Id = @id;", connection);
                command.Parameters.AddWithValue("@status", (int)status);
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool DeleteTask(int id)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand("DELETE FROM Tasks WHERE Id = @id;", connection);
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() == 1;
            }
        }

        // Перетворює поточний рядок DataReader в об'єкт StudyTask.
        private StudyTask ReadTask(SqliteDataReader reader)
        {
            StudyTask task = new StudyTask();
            task.Id = reader.GetInt32(0);
            task.Title = reader.GetString(1);
            task.Description = reader.IsDBNull(2) ? "" : reader.GetString(2);
            task.SubjectId = reader.GetInt32(3);
            task.SubjectName = reader.GetString(4);
            task.Deadline = DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture);
            task.Priority = (TaskPriority)reader.GetInt32(6);
            task.Status = (StudyTaskStatus)reader.GetInt32(7);
            task.CreatedAt = DateTime.Parse(reader.GetString(8), CultureInfo.InvariantCulture);
            return task;
        }

        // ===================== ДИСЦИПЛІНИ (Subjects) =====================

        // Список дисциплін для випадаючих списків.
        public List<Subject> GetSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand("SELECT Id, Name, Teacher FROM Subjects ORDER BY Name;", connection);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(new Subject(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
                    }
                }
            }

            return subjects;
        }

        // Від'єднаний режим: дані завантажуються в DataTable,
        // після чого з'єднання закриваеться, а таблиця живе в пам'яті.
        public DataTable GetSubjectsTable()
        {
            DataTable table = new DataTable("Subjects");

            using (SqliteConnection connection = OpenConnection())
            {
                string sql =
                    "SELECT s.Id, s.Name, s.Teacher, COUNT(t.Id) AS TaskCount " +
                    "FROM Subjects s LEFT JOIN Tasks t ON t.SubjectId = s.Id " +
                    "GROUP BY s.Id, s.Name, s.Teacher ORDER BY s.Name;";

                SqliteCommand command = new SqliteCommand(sql, connection);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    // Load копіює всі рядки з DataReader у DataTable.
                    table.Load(reader);
                }
            }

            return table;
        }

        public int AddSubject(string name, string teacher)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand(
                    "INSERT INTO Subjects (Name, Teacher) VALUES (@name, @teacher); SELECT last_insert_rowid();",
                    connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@teacher", teacher ?? "");
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Кількість завдань, прив'язаних до дисципліни.
        public int CountTasksForSubject(int subjectId)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand("SELECT COUNT(*) FROM Tasks WHERE SubjectId = @id;", connection);
                command.Parameters.AddWithValue("@id", subjectId);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public bool DeleteSubject(int id)
        {
            using (SqliteConnection connection = OpenConnection())
            {
                SqliteCommand command = new SqliteCommand("DELETE FROM Subjects WHERE Id = @id;", connection);
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
