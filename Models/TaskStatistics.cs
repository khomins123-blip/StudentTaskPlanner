namespace StudentTaskPlanner.Models
{
    // Базова статистика, яку рахує TaskAlgorithms.CalculateStatistics.
    public class TaskStatistics
    {
        public int Total { get; set; }
        public int Done { get; set; }
        public int InProgress { get; set; }
        public int New { get; set; }
        public int Overdue { get; set; }
        public int Urgent { get; set; }
        public double DonePercent { get; set; }
    }
}
