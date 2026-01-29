using Ktra1.Data;
using Ktra1.Models;
using Microsoft.EntityFrameworkCore;

namespace Ktra1.Services
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member> CreateMemberAsync(Member member);
        Task<Member> UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(int id);
        Task<List<(Member Member, int CompletedTasks)>> GetTopTeamCarriersAsync(int topCount = 3);
        Task<List<(Member Member, int QuitCount)>> GetTopQuitterAsync(int topCount = 3);
    }

    public class MemberService : IMemberService
    {
        private readonly DpsDbContext _context;

        public MemberService(DpsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members
                .Include(m => m.Assignments)
                .OrderBy(m => m.FullName)
                .ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members
                .Include(m => m.Assignments)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member> CreateMemberAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member> UpdateMemberAsync(Member member)
        {
            var existing = await _context.Members.FindAsync(member.Id);
            if (existing == null)
                throw new Exception("Thành viên không tồn tại");

            existing.FullName = member.FullName;
            existing.Email = member.Email;
            existing.PanicLevel = member.PanicLevel;
            existing.Role = member.Role;

            _context.Members.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Lấy Top 3 thành viên "Gánh team" (Hoàn thành nhiều task nhất)
        /// </summary>
        public async Task<List<(Member Member, int CompletedTasks)>> GetTopTeamCarriersAsync(int topCount = 3)
        {
            var members = await _context.Members
                .Include(m => m.Assignments)
                .ToListAsync();

            var result = members
                .Select(m => (
                    Member: m,
                    CompletedTasks: m.Assignments.Count(a => a.Status == 2) // Status 2 = Đã nộp
                ))
                .OrderByDescending(x => x.CompletedTasks)
                .Take(topCount)
                .ToList();

            return result;
        }

        /// <summary>
        /// Lấy Top 3 thành viên "Bom mìn" (Bỏ cuộc nhiều nhất)
        /// </summary>
        public async Task<List<(Member Member, int QuitCount)>> GetTopQuitterAsync(int topCount = 3)
        {
            var members = await _context.Members
                .Include(m => m.Assignments)
                .ToListAsync();

            var result = members
                .Select(m => (
                    Member: m,
                    QuitCount: m.Assignments.Count(a => a.Status == 3) // Status 3 = Bỏ cuộc
                ))
                .OrderByDescending(x => x.QuitCount)
                .Take(topCount)
                .ToList();

            return result;
        }
    }
}
