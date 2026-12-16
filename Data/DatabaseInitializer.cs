using Microsoft.Data.Sqlite;

namespace StudentTaskPlanner.Data
{
    // Створює таблиці при першому запуску та заповнює їх прикладами.
    public static class DatabaseInitializer
    {
        public const string CreateTablesSql =
            "CREATE TABLE IF NOT EXISTS Subjects (" +
            "    Id      INTEGER PRIMARY KEY AUTOINCREMENT," +
            "    Name    TEXT NOT NULL," +
            "    Teacher TEXT NOT NULL DEFAULT ''" +
            ");" +
            "CREATE TABLE IF NOT EXISTS Tasks (" +
            "    Id          INTEGER PRIMARY KEY AUTOINCREMENT," +
            "    Title       TEXT NOT NULL," +
            "    Description TEXT NOT NULL DEFAULT ''," +
            "    SubjectId   INTEGER NOT NULL," +
            "    Deadline    TEXT NOT NULL," +
            "    Priority    INTEGER NOT NULL DEFAULT 2 CHECK (Priority BETWEEN 1 AND 3)," +
            "    Status      INTEGER NOT NULL DEFAULT 0 CHECK (Status BETWEEN 0 AND 2)," +
            "    CreatedAt   TEXT NOT NULL," +
            "    FOREIGN KEY (SubjectId) REFERENCES Subjects(Id)" +
            ");";

        public static void Initialize(DatabaseManager db)
        {
            using (SqliteConnection connection = db.OpenConnection())
            {
                SqliteCommand create = new SqliteCommand(CreateTablesSql, connection);
                create.ExecuteNonQuery();

                // Якщо дисципліни вже є, значить база заповнена раніше
                SqliteCommand count = new SqliteCommand("SELECT COUNT(*) FROM Subjects;", connection);
                long subjectCount = (long)count.ExecuteScalar();
                if (subjectCount > 0)
                {
                    return;
                }

                // Транхакція: або вставляться всі рядки або жоден.
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    AddSubject(connection, transaction, "Основи програмування", "доц. Коваленко О. П.");
                    AddSubject(connection, transaction, "Бази даних", "ст. викл. Мельник І. В.");
                    AddSubject(connection, transaction, "Вища математика", "проф. Бондар Н. С.");
                    AddSubject(connection, transaction, "Англійська мова", "викл. Ткачук Л. М.");
                    AddSubject(connection, transaction, "Комп'ютерні мережі", "доц. Савчук Р. А.");

                    // Дедлайни задаються відносно поточної дати,
                    // щоб у прикладі були всі стани терміновості.
                    DateTime today = DateTime.Today;
                    AddTask(connection, transaction, "Лабораторна робота №5: класи та об'єкти",
                        "Створити класи Student і Group, продемонструвати конструктори та властивості.",
                        1, today.AddDays(1).AddHours(18), 3, 1);
                    AddTask(connection, transaction, "Курсова робота: розділ 2",
                        "Спроєктувати структуру БД та описати ER-діаграму.",
                        2, today.AddDays(9).AddHours(23).AddMinutes(59), 3, 1);
                    AddTask(connection, transaction, "Розрахункова робота з інтегралів",
                        "Варіант 12, завдання 1-15.",
                        3, today.AddDays(-2).AddHours(10), 2, 0);
                    AddTask(connection, transaction, "Есе «My future profession»",
                        "Обсяг 250-300 слів, надіслати в Moodle.",
                        4, today.AddDays(5).AddHours(12), 1, 0);
                    AddTask(connection, transaction, "Лабораторна робота №3: налаштування IP-адрес",
                        "Захистити звіт у Cisco Packet Tracer.",
                        5, today.AddDays(-6).AddHours(14), 2, 2);
                    AddTask(connection, transaction, "SQL-запити: JOIN та GROUP BY",
                        "Розв'язати 10 задач на навчальній базі «Бібліотека».",
                        2, today.AddDays(2).AddHours(9), 2, 0);
                    AddTask(connection, transaction, "Підготовка до модульної контрольної",
                        "Повторити теми: цикли, масиви, List<T>, обробка винятків.",
                        1, today.AddDays(14).AddHours(8), 3, 0);
                    AddTask(connection, transaction, "Тест з лінійної алгебри",
                        "Онлайн-тест на 20 питань.",
                        3, today.AddDays(-1).AddHours(20), 1, 2);

                    transaction.Commit();
                }
            }
        }

        private static void AddSubject(SqliteConnection connection, SqliteTransaction transaction, string name, string teacher)
        {
            SqliteCommand command = new SqliteCommand(
                "INSERT INTO Subjects (Name, Teacher) VALUES (@name, @teacher);", connection, transaction);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@teacher", teacher);
            command.ExecuteNonQuery();
        }

        private static void AddTask(SqliteConnection connection, SqliteTransaction transaction,
            string title, string description, int subjectId, DateTime deadline, int priority, int status)
        {
            SqliteCommand command = new SqliteCommand(
                "INSERT INTO Tasks (Title, Description, SubjectId, Deadline, Priority, Status, CreatedAt) " +
                "VALUES (@title, @description, @subjectId, @deadline, @priority, @status, @createdAt);",
                connection, transaction);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@description", description);
            command.Parameters.AddWithValue("@subjectId", subjectId);
            command.Parameters.AddWithValue("@deadline", DatabaseManager.ToDbDate(deadline));
            command.Parameters.AddWithValue("@priority", priority);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@createdAt", DatabaseManager.ToDbDate(DateTime.Now.AddDays(-10)));
            command.ExecuteNonQuery();
        }
    }
}
