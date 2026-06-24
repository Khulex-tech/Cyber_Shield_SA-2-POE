namespace Cyber_Shield_SA.Models
{
    /// <summary>
    /// stores and retrieves user conversation memory
    /// </summary>
    public class UserMemory
    {
        public string UserName { get; set; }
        public string FavoriteTopic { get; set; }
        public List<string> ConversationHistory { get; set; }
        public Dictionary<string, int> TopicMentionCount { get; set; }
        public DateTime LastInteraction { get; set; }

        // array of keywords users might use to express interest in a topic
        private string[] interestKeywords = new[]
        {
            "interested in",
            "interest in",
            "favorite topic",
            "favourite topic",
            "favorite is",
            "favourite is",
            "like",
            "love",
            "most concerned about",
            "focus on"
        };

        public UserMemory()
        {
            UserName = "Friend";
            FavoriteTopic = "";
            ConversationHistory = new List<string>();
            TopicMentionCount = new Dictionary<string, int>();
            LastInteraction = DateTime.Now;
        }

        /// <summary>
        /// adds a message to conversation history
        /// </summary>
        public void AddToHistory(string message, bool isUser)
        {
            string prefix = isUser ? "User: " : "Bot: ";
            ConversationHistory.Add(prefix + message);
            LastInteraction = DateTime.Now;
        }

        /// <summary>
        /// detects and records explicit topic interest from user message
        /// </summary>
        public void DetectExplicitTopicInterest(string userMessage, List<string> availableTopics)
        {
            string lowerMessage = userMessage.ToLower();

            // check if user is explicitly stating their interest
            foreach (var keyword in interestKeywords)
            {
                if (lowerMessage.Contains(keyword))
                {
                    // find which topic they're interested in
                    foreach (var topic in availableTopics)
                    {
                        if (lowerMessage.Contains(topic.ToLower()))
                        {
                            FavoriteTopic = topic;
                            return;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// tracks when topics are mentioned
        /// </summary>
        public void RecordTopicMention(string topic)
        {
            if (TopicMentionCount.ContainsKey(topic))
                TopicMentionCount[topic]++;
            else
                TopicMentionCount[topic] = 1;

            // set favorite topic based on mention count
            FavoriteTopic = TopicMentionCount.OrderByDescending(x => x.Value).FirstOrDefault().Key ?? "";
        }

        /// <summary>
        /// clears conversation history
        /// </summary>
        public void ClearHistory()
        {
            ConversationHistory.Clear();
        }
    }
}
