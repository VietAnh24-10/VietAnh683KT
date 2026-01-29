using Ktra1.Models;
using Ktra1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ktra1.Controllers
{
    public class DeadlinesController : Controller
    {
        private readonly IDeadlineService _deadlineService;
        private readonly IMemberService _memberService;
        private readonly IAssignmentService _assignmentService;

        public DeadlinesController(IDeadlineService deadlineService, IMemberService memberService, IAssignmentService assignmentService)
        {
            _deadlineService = deadlineService;
            _memberService = memberService;
            _assignmentService = assignmentService;
        }

        // GET: Deadlines
        public async Task<IActionResult> Index()
        {
            var deadlines = await _deadlineService.GetAllDeadlinesAsync();
            return View(deadlines);
        }

        // GET: Deadlines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineByIdAsync(id.Value);
            if (deadline == null)
                return NotFound();

            ViewBag.AllMembers = await _memberService.GetAllMembersAsync();
            return View(deadline);
        }

        // GET: Deadlines/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Deadlines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TaskName,Description,DueDate,Complexity")] Deadline deadline)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _deadlineService.CreateDeadlineAsync(deadline);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                }
            }
            return View(deadline);
        }

        // GET: Deadlines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineByIdAsync(id.Value);
            if (deadline == null)
                return NotFound();

            return View(deadline);
        }

        // POST: Deadlines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TaskName,Description,DueDate,Complexity")] Deadline deadline)
        {
            if (id != deadline.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _deadlineService.UpdateDeadlineAsync(deadline);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                }
            }
            return View(deadline);
        }

        // GET: Deadlines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineByIdAsync(id.Value);
            if (deadline == null)
                return NotFound();

            return View(deadline);
        }

        // POST: Deadlines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _deadlineService.DeleteDeadlineAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: Assign Member to Deadline
        [HttpPost]
        public async Task<IActionResult> AssignMember(int deadlineId, int memberId, string? comment)
        {
            try
            {
                var assignment = new Assignment
                {
                    DeadlineId = deadlineId,
                    MemberId = memberId,
                    Status = 0,
                    Comment = comment
                };

                await _assignmentService.CreateAssignmentAsync(assignment);
                return RedirectToAction("Details", new { id = deadlineId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Details", new { id = deadlineId });
            }
        }

        // POST: Update Assignment Status
        [HttpPost]
        public async Task<IActionResult> UpdateAssignmentStatus(int assignmentId, int status, int deadlineId)
        {
            try
            {
                var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
                if (assignment != null)
                {
                    assignment.Status = status;
                    await _assignmentService.UpdateAssignmentAsync(assignment);
                }
                return RedirectToAction("Details", new { id = deadlineId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Details", new { id = deadlineId });
            }
        }

        // POST: Delete Assignment
        [HttpPost]
        public async Task<IActionResult> RemoveAssignment(int assignmentId, int deadlineId)
        {
            try
            {
                await _assignmentService.DeleteAssignmentAsync(assignmentId);
                return RedirectToAction("Details", new { id = deadlineId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Details", new { id = deadlineId });
            }
        }
    }
}
