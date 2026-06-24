using Cyber_Shield_SA.Models;

namespace Cyber_Shield_SA.Services
{
    public class QuizService
    {
        private readonly DatabaseService databaseService;
        private readonly List<QuizQuestion> questions;

        public QuizService(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
            questions = CreateQuestions();
        }

        public List<QuizQuestion> GetQuestions()
        {
            return questions;
        }

        public bool CheckAnswer(QuizQuestion question, string answer)
        {
            return question.CorrectAnswer.Equals(answer.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public async Task<QuizAttempt> SaveAttemptAsync(int score, int totalQuestions)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            QuizAttempt attempt = new QuizAttempt
            {
                Score = score,
                TotalQuestions = totalQuestions,
                CompletedAt = DateTime.Now
            };

            context.QuizAttempts.Add(attempt);
            await context.SaveChangesAsync();
            return attempt;
        }

        private List<QuizQuestion> CreateQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    QuestionText = "Which password is the safest choice?",
                    Options = new List<string> { "password123", "Odirile2026", "River!Glass7-Candle", "12345678" },
                    CorrectAnswer = "River!Glass7-Candle",
                    Explanation = "A long, unique passphrase with varied characters is harder to guess or crack."
                },
                new QuizQuestion
                {
                    QuestionText = "It is safe to reuse one strong password on every account.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswer = "False",
                    Explanation = "A breach on one site could expose every account that uses the same password.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    QuestionText = "What should you do with an unexpected email asking you to verify your bank account?",
                    Options = new List<string> { "Click the link quickly", "Reply with your details", "Contact the bank using its official website or number", "Forward it to friends" },
                    CorrectAnswer = "Contact the bank using its official website or number",
                    Explanation = "Use trusted contact details instead of links or numbers supplied in a suspicious message."
                },
                new QuizQuestion
                {
                    QuestionText = "Malware can be hidden in email attachments and unofficial downloads.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswer = "True",
                    Explanation = "Attachments and downloads are common ways for malicious software to spread.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    QuestionText = "Which action best protects your privacy on social media?",
                    Options = new List<string> { "Share your live location", "Review privacy settings regularly", "Accept every friend request", "Post identity documents" },
                    CorrectAnswer = "Review privacy settings regularly",
                    Explanation = "Privacy settings help you control who can see your posts and personal details."
                },
                new QuizQuestion
                {
                    QuestionText = "What is a good sign that a website connection is encrypted?",
                    Options = new List<string> { "The address starts with HTTPS", "The page has many adverts", "The text is colourful", "The site asks for a password" },
                    CorrectAnswer = "The address starts with HTTPS",
                    Explanation = "HTTPS encrypts data sent between your browser and the website, although you must still check that the site itself is legitimate."
                },
                new QuizQuestion
                {
                    QuestionText = "Two-factor authentication adds another check after your password.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswer = "True",
                    Explanation = "The second factor makes an account harder to access when a password is stolen.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    QuestionText = "A caller creates urgency and asks for your one-time PIN. What type of attack is this?",
                    Options = new List<string> { "Software update", "Social engineering", "Data backup", "Encryption" },
                    CorrectAnswer = "Social engineering",
                    Explanation = "Social engineering manipulates people into revealing information or taking unsafe actions."
                },
                new QuizQuestion
                {
                    QuestionText = "An online prize that requires an upfront payment is likely a scam.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswer = "True",
                    Explanation = "Unexpected prizes that demand fees or banking details are a common scam pattern.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    QuestionText = "Where should you download an application from?",
                    Options = new List<string> { "Any pop-up advert", "An unknown file-sharing link", "The official website or trusted app store", "A message from a stranger" },
                    CorrectAnswer = "The official website or trusted app store",
                    Explanation = "Official sources reduce the risk of receiving a modified or malicious installer."
                },
                new QuizQuestion
                {
                    QuestionText = "What is the safest response to a suspicious link from a friend's hacked account?",
                    Options = new List<string> { "Open it to investigate", "Send your password", "Verify with your friend through another channel", "Post it publicly" },
                    CorrectAnswer = "Verify with your friend through another channel",
                    Explanation = "A separate trusted channel helps confirm whether your friend really sent the message."
                },
                new QuizQuestion
                {
                    QuestionText = "Software updates can fix security weaknesses.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswer = "True",
                    Explanation = "Updates often include patches for vulnerabilities that attackers could exploit.",
                    IsTrueFalse = true
                }
            };
        }
    }
}
