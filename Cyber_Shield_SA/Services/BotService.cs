using Cyber_Shield_SA.Models;

namespace Cyber_Shield_SA.Services
{
    public delegate void BotResponseHandler(string message);

    public class BotService
    {
        public event BotResponseHandler? OnResponseGenerated;

        private List<Topic> topics;
        private UserMemory userMemory;
        private SentimentService sentimentService;
        private Random random;

        public BotService()
        {
            topics = new List<Topic>();
            userMemory = new UserMemory();
            sentimentService = new SentimentService();
            random = new Random();

            InitializeTopics();
        }

        /// <summary>
        /// gets list of topic keywords for memory detection
        /// </summary>
        public List<string> GetTopicKeywords()
        {
            return topics.Select(t => t.Keyword).ToList();
        }

        private void InitializeTopics()
        {
            topics.Add(new Topic(
                "password",
                "Password Security",
                new[] {
                    "Strong passwords are your first line of defense! Use at least 12 characters with uppercase, lowercase, numbers, and symbols.",
                    "Never reuse passwords across different accounts. If one site gets hacked, your other accounts remain secure.",
                    "Consider using a password manager like Bitwarden or 1Password to securely store your passwords."
                },
                new[] {
                    "Enable two-factor authentication for your most important accounts.",
                    "Change your passwords every 3-6 months for maximum security.",
                    "Use a passphrase instead of a password - it's easier to remember and more secure!"
                }
            ));

            topics.Add(new Topic(
                "phishing",
                "Phishing Attacks",
                new[] {
                    "Phishing emails try to trick you into giving away personal information. Always check the sender's email address carefully!",
                    "Never click links in suspicious emails. Instead, go directly to the website by typing the URL yourself.",
                    "Look out for urgent language like 'Confirm immediately' or 'Update required' - these are common phishing tactics."
                },
                new[] {
                    "Hover over links to see the real URL before clicking.",
                    "Check for misspellings in company names - scammers often use similar-looking domain names.",
                    "When in doubt, contact the company directly using a number from their official website."
                }
            ));

            topics.Add(new Topic(
                "scam",
                "Online Scams",
                new[] {
                    "Scammers often pose as banks, government agencies, or popular services. Banks will never ask for your password via email.",
                    "If an offer seems too good to be true, it probably is! Be skeptical of unrealistic promises.",
                    "Verify requests by contacting the organization directly using official contact information."
                },
                new[] {
                    "Never send money to unknown people online.",
                    "Be cautious of romance scams - scammers build trust before asking for money.",
                    "Report scams to your local authorities and the organization being impersonated."
                }
            ));

            topics.Add(new Topic(
                "privacy",
                "Privacy Protection",
                new[] {
                    "Review your social media privacy settings regularly. Limit who can see your personal information.",
                    "Be cautious about what personal information you share online - it can be used against you.",
                    "Use privacy-focused browsers and extensions like uBlock Origin to prevent tracking."
                },
                new[] {
                    "Disable location services for apps that don't need it.",
                    "Opt out of data collection when companies offer that option.",
                    "Use a VPN when connecting to public WiFi to protect your data."
                }
            ));

            topics.Add(new Topic(
                "ransomware",
                "Ransomware Protection",
                new[] {
                    "Ransomware encrypts your files and demands payment. The best defense is regular backups!",
                    "Never pay ransoms - there's no guarantee you'll get your files back, and you'll fund criminal activity.",
                    "Keep your operating system and software updated to patch security vulnerabilities."
                },
                new[] {
                    "Backup your important files to an external drive or cloud storage regularly.",
                    "Be cautious with email attachments, especially from unknown senders.",
                    "Use reliable antivirus software and keep it updated."
                }
            ));

            topics.Add(new Topic(
                "firewall",
                "Firewall Basics",
                new[] {
                    "A firewall monitors incoming and outgoing network traffic. Windows and Mac both have built-in firewalls.",
                    "Firewalls block unauthorized access to your computer while allowing legitimate traffic.",
                    "Always keep your firewall enabled for protection against malware and hacking attempts."
                },
                new[] {
                    "Consider using a hardware firewall on your home network.",
                    "Regularly check your firewall logs to identify suspicious activity.",
                    "Configure firewall rules to be as restrictive as possible while maintaining functionality."
                }
            ));

            topics.Add(new Topic(
                "encryption",
                "Data Encryption",
                new[] {
                    "Encryption scrambles your data so only those with the decryption key can read it.",
                    "Use end-to-end encryption for sensitive communications with messaging apps like Signal.",
                    "Enable full disk encryption on your computer to protect all your files, even if it's stolen."
                },
                new[] {
                    "Use HTTPS websites (look for the padlock icon) to encrypt data in transit.",
                    "Encrypt sensitive files before sending them via email.",
                    "Windows BitLocker and macOS FileVault provide whole-disk encryption."
                }
            ));

            topics.Add(new Topic(
                "antivirus",
                "Antivirus Software",
                new[] {
                    "Antivirus software detects and removes malware from your computer.",
                    "Keep your antivirus definitions updated to protect against the latest threats.",
                    "Combine antivirus with good browsing habits - don't visit suspicious websites or download from untrusted sources."
                },
                new[] {
                    "Windows Defender (built-in) is quite effective for most users.",
                    "Run regular scans to check for infections.",
                    "Consider premium antivirus for additional features like ransomware protection."
                }
            ));

            topics.Add(new Topic(
                "2fa",
                "Two-Factor Authentication",
                new[] {
                    "2FA adds an extra security layer beyond passwords. Even if someone has your password, they can't access your account without the second factor.",
                    "Use authenticator apps like Google Authenticator or Microsoft Authenticator instead of SMS when possible - they're more secure.",
                    "Save backup codes when setting up 2FA - you'll need them if you lose access to your authenticator."
                },
                new[] {
                    "Enable 2FA on your email account first - it's the key to your other accounts.",
                    "Use hardware security keys like YubiKey for maximum security.",
                    "2FA prevents unauthorized access even if your password is compromised."
                }
            ));

            topics.Add(new Topic(
                "safe browsing",
                "Safe Browsing Habits",
                new[] {
                    "Only download software from official websites or trusted app stores.",
                    "Keep your browser and extensions updated to patch security vulnerabilities.",
                    "Be cautious of pop-ups and fake download buttons - they often contain malware."
                },
                new[] {
                    "Use a password manager to avoid typing passwords on potentially compromised sites.",
                    "Check if a website is legitimate before entering personal information.",
                    "Use browser extensions like uBlock Origin to block malicious ads and trackers."
                }
            ));

            topics.Add(new Topic(
                "cybersecurity",
                "General Cybersecurity",
                new[] {
                    "Cybersecurity is about protecting your digital life from criminals and malicious actors.",
                    "The best defense combines technology (firewalls, antivirus) with good habits (strong passwords, caution with links).",
                    "Stay informed about new threats and security best practices - the digital landscape changes rapidly."
                },
                new[] {
                    "Regular software updates are crucial for security.",
                    "Use strong, unique passwords for all your important accounts.",
                    "Think before you click - most security breaches start with human error."
                }
            ));
        }

        /// <summary>
        /// processes user input and generates bot response
        /// </summary>
        public async Task<string> ProcessUserInputAsync(string userInput)
        {
            string response = "";

            userMemory.AddToHistory(userInput, true);

            // detect sentiment first so empathy is always included regardless of which path we take
            SentimentService.Sentiment sentiment = sentimentService.DetectSentiment(userInput);
            string empathy = sentimentService.GetEmpathyResponse(sentiment);
            if (!string.IsNullOrEmpty(empathy))
            {
                response = empathy;
            }

            // add supportive tip for worried or frustrated users
            if (sentiment == SentimentService.Sentiment.Worried || sentiment == SentimentService.Sentiment.Frustrated || sentiment == SentimentService.Sentiment.Scared)
            {
                response += sentimentService.GetSupportiveTip();
                userMemory.AddToHistory(response, false);
                OnResponseGenerated?.Invoke(response);
                await SimulateTypingAsync();
                return response;
            }

            string lowerInput = userInput.ToLower();

            // check for memory-related queries
            if (lowerInput.Contains("remember") || lowerInput.Contains("about me") || lowerInput.Contains("my favorite") || lowerInput.Contains("my favourite"))
            {
                return await HandleMemoryQuery(response);
            }

            // detect explicit topic interest and store it
            userMemory.DetectExplicitTopicInterest(userInput, GetTopicKeywords());

            if (lowerInput.Contains("clear") || lowerInput.Contains("reset"))
            {
                userMemory.ClearHistory();
                response = "Chat history cleared! Let's start fresh.";
                OnResponseGenerated?.Invoke(response);
                return response;
            }

            if (lowerInput.Contains("history"))
            {
                return await HandleHistoryQuery();
            }

            if (lowerInput.Contains("tip"))
            {
                string tip = GetRandomTip();
                response += tip;
                userMemory.AddToHistory(response, false);
                OnResponseGenerated?.Invoke(response);
                await SimulateTypingAsync();
                return response;
            }

            if (lowerInput.Contains("tell me more") || lowerInput.Contains("explain more") || lowerInput.Contains("another tip"))
            {
                if (!string.IsNullOrEmpty(userMemory.FavoriteTopic))
                {
                    Topic? topicObj = topics.FirstOrDefault(t => t.Keyword.Equals(userMemory.FavoriteTopic, StringComparison.OrdinalIgnoreCase));
                    if (topicObj != null)
                    {
                        string moreTip = topicObj.MoreTips[random.Next(topicObj.MoreTips.Length)];
                        response += $"Here's another tip about {topicObj.Title}: {moreTip}";
                        userMemory.AddToHistory(response, false);
                        OnResponseGenerated?.Invoke(response);
                        await SimulateTypingAsync();
                        return response;
                    }
                }
            }

            Topic? matchedTopic = FindMatchingTopic(userInput);

            if (matchedTopic != null)
            {
                userMemory.RecordTopicMention(matchedTopic.Keyword);

                string topicResponse = matchedTopic.Responses[random.Next(matchedTopic.Responses.Length)];

                response += $"Great question about {matchedTopic.Title}! {topicResponse}";

                if (!string.IsNullOrEmpty(userMemory.FavoriteTopic) && userMemory.FavoriteTopic != matchedTopic.Keyword)
                {
                    response += $" Since you're interested in {userMemory.FavoriteTopic}, remember that these principles apply there too!";
                }
            }
            else
            {
                response += "I'm not sure I understand. Could you try rephrasing? I can help with topics like password security, phishing, scams, privacy, ransomware, firewalls, encryption, antivirus, 2FA, and safe browsing.";
            }

            userMemory.AddToHistory(response, false);

            OnResponseGenerated?.Invoke(response);

            await SimulateTypingAsync();

            return response;
        }

        /// <summary>
        /// handles user queries about remembered information
        /// </summary>
        private async Task<string> HandleMemoryQuery(string initialResponse)
        {
            string response = initialResponse;

            if (string.IsNullOrEmpty(userMemory.UserName) || userMemory.UserName == "Friend")
            {
                response += "I don't have your name yet. What should I call you?";
            }
            else if (string.IsNullOrEmpty(userMemory.FavoriteTopic))
            {
                response += $"I remember your name is {userMemory.UserName}. I haven't learned your favorite topic yet - tell me what cybersecurity topic interests you most!";
            }
            else
            {
                response += $"I remember you're {userMemory.UserName}, and your favorite topic is {userMemory.FavoriteTopic}!";
            }

            userMemory.AddToHistory(response, false);
            OnResponseGenerated?.Invoke(response);
            await SimulateTypingAsync();
            return response;
        }

        /// <summary>
        /// handles history display requests
        /// </summary>
        private async Task<string> HandleHistoryQuery()
        {
            if (userMemory.ConversationHistory.Count == 0)
            {
                string noHistoryResponse = "There's no conversation history yet. Start chatting!";
                OnResponseGenerated?.Invoke(noHistoryResponse);
                return noHistoryResponse;
            }

            string historyResponse = "Here's our conversation so far:\n\n";
            foreach (var message in userMemory.ConversationHistory)
            {
                historyResponse += message + "\n";
            }

            userMemory.AddToHistory(historyResponse, false);
            OnResponseGenerated?.Invoke(historyResponse);
            await SimulateTypingAsync();
            return historyResponse;
        }

        /// <summary>
        /// finds topic matching user keywords
        /// </summary>
        private Topic? FindMatchingTopic(string userInput)
        {
            string lowerInput = userInput.ToLower();

            foreach (var topic in topics)
            {
                if (lowerInput.Contains(topic.Keyword))
                {
                    return topic;
                }
            }

            return null;
        }

        /// <summary>
        /// simulates typing delay using async/await instead of thread.sleep
        /// </summary>
        private async Task SimulateTypingAsync()
        {
            await Task.Delay(random.Next(300, 800));
        }

        /// <summary>
        /// gets greeting message
        /// </summary>
        public string GetGreeting()
        {
            string[] greetings = new[]
            {
                "Hello. I'm Cyber Shield, your cybersecurity awareness assistant. I'm here to help keep you safe online.",
                "Welcome to Cyber Shield. I'm here to provide guidance on cybersecurity topics and online safety.",
                "Hi there. I'm your cybersecurity assistant. Ask me about any cybersecurity topic and I'll help you understand it better.",
                "Greetings. Let's talk about staying safe in the digital world. What would you like to know?"
            };

            return greetings[random.Next(greetings.Length)];
        }

        /// <summary>
        /// gets a random tip
        /// </summary>
        public string GetRandomTip()
        {
            Topic randomTopic = topics[random.Next(topics.Count)];
            string tip = randomTopic.MoreTips[random.Next(randomTopic.MoreTips.Length)];
            return $"{randomTopic.Title}: {tip}";
        }

        /// <summary>
        /// gets conversation history
        /// </summary>
        public List<string> GetConversationHistory()
        {
            return userMemory.ConversationHistory;
        }

        /// <summary>
        /// gets user memory
        /// </summary>
        public UserMemory GetUserMemory()
        {
            return userMemory;
        }
    }
}
