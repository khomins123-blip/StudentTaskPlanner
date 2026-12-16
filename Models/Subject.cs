namespace StudentTaskPlanner.Models
{
    // Навчальна дисципліна (рядок таблиці Subjects).
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }

        public Subject()
        {
            Name = "";
            Teacher = "";
        }

        public Subject(int id, string name, string teacher)
        {
            Id = id;
            Name = name;
            Teacher = teacher;
        }
    }
}
