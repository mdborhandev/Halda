namespace Halda.Core.DTO.Learning
{
    public class TrainingDTO
    {
        public string TrainingTitle { get; set; }
        public string Purpose { get; set; }
        public string Instructor { get; set; }
        public string Duration { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public List<EmployeeTrainingDTO> EmployeeTrainings { get; set; }
    }
}
