namespace TrainingProject.Models
{
    public class Technology
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<InterviewQuestions> InterviewQuestions { get; set; }
    }
}