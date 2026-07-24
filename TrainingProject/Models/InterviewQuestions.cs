namespace TrainingProject.Models
{
    public class InterviewQuestions
    {
        public int Id { get; set; }

        public int TechnologyId { get; set; }

        public string Question { get; set; }

        public string Answer { get; set; }

        public Technology Technology { get; set; }
    }
}