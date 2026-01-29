namespace Ktra1.Models
{
    public class StatisticsViewModel
    {
        public int TotalDeadlines { get; set; }
        public int OverdueDeadlines { get; set; }
        public int UpcomingDeadlines { get; set; }
        public List<TopMemberDto> TopCarriers { get; set; } = new();
        public List<TopMemberDto> TopQuitters { get; set; } = new();
    }

    public class TopMemberDto
    {
        public string MemberName { get; set; } = string.Empty;
        public string MemberRole { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
