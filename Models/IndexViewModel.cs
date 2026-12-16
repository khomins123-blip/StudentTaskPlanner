namespace StudentTaskPlanner.Models
{
    // Дані, які контролер передає на головну сторінку.
    public class IndexViewModel
    {
        public List<StudyTask> Tasks { get; set; }
        public List<Subject> Subjects { get; set; }
        public TaskStatistics Stats { get; set; }

        // Поточні значення фільтрів (0 або -1 означає «усі»).
        public int SubjectId { get; set; }
        public int Status { get; set; }
        public string Search { get; set; }
        public string SortBy { get; set; }

        public IndexViewModel()
        {
            Tasks = new List<StudyTask>();
            Subjects = new List<Subject>();
            Stats = new TaskStatistics();
            Status = -1;
            Search = "";
            SortBy = "deadline_asc";
        }
    }
}
