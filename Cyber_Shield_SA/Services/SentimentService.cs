namespace Cyber_Shield_SA.Services
{
    public class SentimentService
    {
        private Dictionary<string, string> sentimentKeywords = new Dictionary<string, string>();

        public enum Sentiment
        {
            Positive,
            Negative,
            Worried,
            Scared,
            Frustrated,
            Unsure,
            Confused,
            Curious,
            Neutral
        }

        public SentimentService()
        {
            InitializeSentimentKeywords();
        }

        private void InitializeSentimentKeywords()
        {
            sentimentKeywords = new Dictionary<string, string>
            {
                // positive sentiments
                { "great", "Positive" },
                { "thanks", "Positive" },
                { "thank you", "Positive" },
                { "helpful", "Positive" },
                { "perfect", "Positive" },
                { "awesome", "Positive" },
                { "love it", "Positive" },
                { "appreciate", "Positive" },

                // worried sentiments - user expresses concern
                { "worried", "Worried" },
                { "concerned", "Worried" },
                { "concerned about", "Worried" },
                { "worried about", "Worried" },

                // scared/afraid sentiments - user expresses fear
                { "scared", "Scared" },
                { "afraid", "Scared" },
                { "frightened", "Scared" },
                { "terrified", "Scared" },

                // frustrated sentiments - user is frustrated
                { "frustrated", "Frustrated" },
                { "angry", "Frustrated" },
                { "stressed", "Frustrated" },
                { "fed up", "Frustrated" },
                { "annoyed", "Frustrated" },

                // unsure sentiments - user lacks confidence
                { "not sure", "Unsure" },
                { "unsure", "Unsure" },
                { "uncertain", "Unsure" },
                { "not confident", "Unsure" },
                { "maybe", "Unsure" },

                // negative sentiments - general distress
                { "anxious", "Negative" },
                { "hacked", "Negative" },
                { "attacked", "Negative" },
                { "stolen", "Negative" },
                { "compromised", "Negative" },
                { "panicking", "Negative" },
                { "nervous", "Negative" },

                // confused sentiments - user lacks understanding
                { "confused", "Confused" },
                { "don't understand", "Confused" },
                { "dont understand", "Confused" },
                { "unclear", "Confused" },
                { "lost", "Confused" },
                { "no idea", "Confused" },
                { "huh", "Confused" },
                { "what does", "Confused" },
                { "what is", "Confused" },
                { "what are", "Confused" },

                // curious sentiments - user wants to learn
                { "curious", "Curious" },
                { "interested", "Curious" },
                { "tell me more", "Curious" },
                { "explain", "Curious" },
                { "how does", "Curious" },
                { "how do", "Curious" },
                { "why does", "Curious" },
                { "why do", "Curious" },
                { "learn more", "Curious" }
            };
        }

        /// <summary>
        /// detects sentiment from user message
        /// </summary>
        public Sentiment DetectSentiment(string userMessage)
        {
            string lowerMessage = userMessage.ToLower();

            foreach (var kvp in sentimentKeywords)
            {
                if (lowerMessage.Contains(kvp.Key))
                {
                    return (Sentiment)Enum.Parse(typeof(Sentiment), kvp.Value);
                }
            }

            return Sentiment.Neutral;
        }

        /// <summary>
        /// gets an empathetic response based on sentiment
        /// </summary>
        public string GetEmpathyResponse(Sentiment sentiment)
        {
            return sentiment switch
            {
                Sentiment.Positive => "That's great to hear! ",
                Sentiment.Worried => "I understand your concerns - that's a valid feeling. Let me help you feel more secure. ",
                Sentiment.Scared => "It's completely understandable to feel scared about security issues. I'm here to help you protect yourself. ",
                Sentiment.Frustrated => "I hear your frustration - these issues can feel overwhelming. Let me give you practical solutions that actually work. ",
                Sentiment.Unsure => "It's okay to be unsure - I'll help clarify this for you. ",
                Sentiment.Confused => "No worries at all, this stuff can be tricky. Let me break it down for you. ",
                Sentiment.Curious => "Great that you want to learn more - curiosity is the first step to staying safe online. ",
                Sentiment.Negative => "I'm sorry you're feeling that way - you're in the right place. Let me help. ",
                _ => ""
            };
        }

        /// <summary>
        /// gets a supportive cybersecurity tip for worried or frustrated users
        /// </summary>
        public string GetSupportiveTip()
        {
            string[] supportiveTips = new[]
            {
                "Start with the basics: use a strong password with uppercase, numbers, and symbols. That's your strongest defense.",
                "Enable two-factor authentication on your most important accounts. It's one of the best security moves you can make.",
                "Keep your software updated - updates patch security holes that hackers exploit. Don't skip them.",
                "Never rush to click links in emails, especially from banks or services you use. When in doubt, go to the website directly.",
                "Back up your important files regularly. If ransomware strikes, you can recover without paying the criminals.",
                "Use a password manager like Bitwarden. It removes the stress of remembering complex passwords.",
                "Check your privacy settings on social media. You control who sees your personal information.",
                "Use a VPN on public WiFi. Public networks are common hunting grounds for hackers."
            };

            Random random = new Random();
            return supportiveTips[random.Next(supportiveTips.Length)];
        }
    }
}
