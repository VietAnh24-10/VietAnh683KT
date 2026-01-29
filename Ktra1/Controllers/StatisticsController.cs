using Ktra1.Models;
using Ktra1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ktra1.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IDeadlineService _deadlineService;

        public StatisticsController(IMemberService memberService, IDeadlineService deadlineService)
        {
            _memberService = memberService;
            _deadlineService = deadlineService;
        }

        // GET: Statistics
        public async Task<IActionResult> Index()
        {
            var topCarriers = await _memberService.GetTopTeamCarriersAsync(3);
            var topQuitters = await _memberService.GetTopQuitterAsync(3);
            var allDeadlines = await _deadlineService.GetAllDeadlinesAsync();

            var model = new StatisticsViewModel
            {
                TotalDeadlines = allDeadlines.Count,
                OverdueDeadlines = allDeadlines.Count(d => d.DueDate < DateTime.Now),
                UpcomingDeadlines = allDeadlines.Count(d => d.DueDate >= DateTime.Now && d.DueDate <= DateTime.Now.AddDays(1)),
                TopCarriers = topCarriers.Select(x => new TopMemberDto
                {
                    MemberName = x.Member.FullName,
                    MemberRole = x.Member.Role,
                    Count = x.CompletedTasks
                }).ToList(),
                TopQuitters = topQuitters.Select(x => new TopMemberDto
                {
                    MemberName = x.Member.FullName,
                    MemberRole = x.Member.Role,
                    Count = x.QuitCount
                }).ToList()
            };

            return View(model);
        }
    }
}
