namespace Cyber_Shield_SA.Models
{
    /// <summary>
    /// represents a cybersecurity topic with keyword and responses
    /// </summary>
    public class Topic
    {
        public string Keyword { get; set; }
        public string Title { get; set; }
        public string[] Responses { get; set; }
        public string[] MoreTips { get; set; }

        public Topic(string keyword, string title, string[] responses, string[] moreTips)
        {
            Keyword = keyword;
            Title = title;
            Responses = responses;
            MoreTips = moreTips;
        }
    }
}
