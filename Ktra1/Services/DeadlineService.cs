using Ktra1.Data;
using Ktra1.Models;
using Microsoft.EntityFrameworkCore;

namespace Ktra1.Services
{
    public interface IDeadlineService
    {
        Task<List<Deadline>> GetAllDeadlinesAsync();
        Task<Deadline?> GetDeadlineByIdAsync(int id);
        Task<Deadline> CreateDeadlineAsync(Deadline deadline);
        Task<Deadline> UpdateDeadlineAsync(Deadline deadline);
        Task<bool> DeleteDeadlineAsync(int id);
        Task<Assignment> SuggestHeroAsync(int deadlineId);
        Task<List<Assignment>> GetAssignmentsByDeadlineAsync(int deadlineId);
    }

    public class DeadlineService : IDeadlineService
    {
        private readonly DpsDbContext _context;

        public DeadlineService(DpsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Deadline>> GetAllDeadlinesAsync()
        {
            return await _context.Deadlines
                .Include(d => d.Assignments)
                .ThenInclude(a => a.Member)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<Deadline?> GetDeadlineByIdAsync(int id)
        {
            return await _context.Deadlines
                .Include(d => d.Assignments)
                .ThenInclude(a => a.Member)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Deadline> CreateDeadlineAsync(Deadline deadline)
        {
            deadline.CreatedDate = DateTime.Now;
            _context.Deadlines.Add(deadline);
            await _context.SaveChangesAsync();

            // If complexity is 5, suggest hero
            if (deadline.Complexity == 5)
            {
                await SuggestHeroAsync(deadline.Id);
            }

            return deadline;
        }

        public async Task<Deadline> UpdateDeadlineAsync(Deadline deadline)
        {
            var existing = await _context.Deadlines.FindAsync(deadline.Id);
            if (existing == null)
                throw new Exception("Deadline không tồn tại");

            existing.TaskName = deadline.TaskName;
            existing.Description = deadline.Description;
            existing.DueDate = deadline.DueDate;
            existing.Complexity = deadline.Complexity;

            _context.Deadlines.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteDeadlineAsync(int id)
        {
            var deadline = await _context.Deadlines.FindAsync(id);
            if (deadline == null)
                return false;

            _context.Deadlines.Remove(deadline);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Logic: Khi một Deadline có Complexity = 5 được tạo ra:
        /// - Tìm những thành viên có PanicLevel < 30 (những người còn bình tĩnh)
        /// - Lấy ra người có ít task nhất và tự động gán vào bảng Assignments
        /// </summary>
        public async Task<Assignment> SuggestHeroAsync(int deadlineId)
        {
            var deadline = await _context.Deadlines
                .Include(d => d.Assignments)
                .FirstOrDefaultAsync(d => d.Id == deadlineId);

            if (deadline == null)
                throw new Exception("Deadline không tồn tại");

            // Tìm những thành viên có PanicLevel < 30
            var calmMembers = await _context.Members
                .Where(m => m.PanicLevel < 30)
                .ToListAsync();

            if (calmMembers.Count == 0)
                throw new Exception("Không có thành viên nào đủ bình tĩnh để gánh task này");

            // Lấy ra người có ít task nhất
            var memberWithLeastTasks = calmMembers
                .AsEnumerable()
                .OrderBy(m => 
                {
                    return _context.Assignments
                        .Count(a => a.MemberId == m.Id && a.Status != 3); // Không tính bỏ cuộc
                })
                .FirstOrDefault();

            if (memberWithLeastTasks == null)
                throw new Exception("Không thể tìm thành viên thích hợp");

            // Tự động gán vào bảng Assignments
            var assignment = new Assignment
            {
                MemberId = memberWithLeastTasks.Id,
                DeadlineId = deadlineId,
                Status = 0, // Chưa làm
                AssignedDate = DateTime.Now
            };

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            return assignment;
        }

        public async Task<List<Assignment>> GetAssignmentsByDeadlineAsync(int deadlineId)
        {
            return await _context.Assignments
                .Where(a => a.DeadlineId == deadlineId)
                .Include(a => a.Member)
                .ToListAsync();
        }
    }
}
