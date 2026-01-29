using Ktra1.Data;
using Ktra1.Models;
using Microsoft.EntityFrameworkCore;

namespace Ktra1.Services
{
    public interface IAssignmentService
    {
        Task<List<Assignment>> GetAllAssignmentsAsync();
        Task<Assignment?> GetAssignmentByIdAsync(int id);
        Task<Assignment> CreateAssignmentAsync(Assignment assignment);
        Task<Assignment> UpdateAssignmentAsync(Assignment assignment);
        Task<bool> DeleteAssignmentAsync(int id);
    }

    public class AssignmentService : IAssignmentService
    {
        private readonly DpsDbContext _context;

        public AssignmentService(DpsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Assignment>> GetAllAssignmentsAsync()
        {
            return await _context.Assignments
                .Include(a => a.Member)
                .Include(a => a.Deadline)
                .OrderByDescending(a => a.AssignedDate)
                .ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(int id)
        {
            return await _context.Assignments
                .Include(a => a.Member)
                .Include(a => a.Deadline)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Assignment> CreateAssignmentAsync(Assignment assignment)
        {
            assignment.AssignedDate = DateTime.Now;
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<Assignment> UpdateAssignmentAsync(Assignment assignment)
        {
            var existing = await _context.Assignments.FindAsync(assignment.Id);
            if (existing == null)
                throw new Exception("Phân công không tồn tại");

            existing.MemberId = assignment.MemberId;
            existing.DeadlineId = assignment.DeadlineId;
            existing.Status = assignment.Status;
            existing.Comment = assignment.Comment;

            _context.Assignments.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAssignmentAsync(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null)
                return false;

            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
