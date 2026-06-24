namespace Cyber_Shield_SA.Models
{
    public class QuizAttempt
    {
        public int QuizAttemptId { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
