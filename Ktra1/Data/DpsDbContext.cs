using Microsoft.EntityFrameworkCore;
using Ktra1.Models;

namespace Ktra1.Data
{
    public class DpsDbContext : DbContext
    {
        public DpsDbContext(DbContextOptions<DpsDbContext> options) : base(options)
        {
        }

        // Table names with prefix 683 (last 3 digits of MSSV 1871020683)
        public DbSet<Member> Members { get; set; }
        public DbSet<Deadline> Deadlines { get; set; }
        public DbSet<Assignment> Assignments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(w => 
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names with 683_ prefix
            modelBuilder.Entity<Member>().ToTable("683_Members");
            modelBuilder.Entity<Deadline>().ToTable("683_Deadlines");
            modelBuilder.Entity<Assignment>().ToTable("683_Assignments");

            // Configure relationships
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Member)
                .WithMany(m => m.Assignments)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Deadline)
                .WithMany(d => d.Assignments)
                .HasForeignKey(a => a.DeadlineId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    Id = 1,
                    FullName = "Đặng Việt Anh",
                    Email = "vietanh@example.com",
                    PanicLevel = 15,
                    Role = "Leader"
                },
                new Member
                {
                    Id = 2,
                    FullName = "Nguyễn Văn A",
                    Email = "vana@example.com",
                    PanicLevel = 85,
                    Role = "Member"
                },
                new Member
                {
                    Id = 3,
                    FullName = "Trần Thị B",
                    Email = "thib@example.com",
                    PanicLevel = 45,
                    Role = "Member"
                },
                new Member
                {
                    Id = 4,
                    FullName = "Lê Hoàng C",
                    Email = "hoangc@example.com",
                    PanicLevel = 25,
                    Role = "Member"
                },
                new Member
                {
                    Id = 5,
                    FullName = "Phạm Minh D",
                    Email = "minhd@example.com",
                    PanicLevel = 60,
                    Role = "Member"
                }
            );

            modelBuilder.Entity<Deadline>().HasData(
                new Deadline
                {
                    Id = 1,
                    TaskName = "Fix bug login",
                    Description = "Sửa lỗi đăng nhập không hoạt động",
                    DueDate = DateTime.Now.AddDays(5),
                    Complexity = 3,
                    CreatedDate = DateTime.Now
                },
                new Deadline
                {
                    Id = 2,
                    TaskName = "Thiết kế Database",
                    Description = "Thiết kế schema cho hệ thống mới",
                    DueDate = DateTime.Now.AddDays(2),
                    Complexity = 4,
                    CreatedDate = DateTime.Now
                },
                new Deadline
                {
                    Id = 3,
                    TaskName = "Tái cấu trúc API",
                    Description = "Tái cấu trúc toàn bộ API theo chuẩn REST",
                    DueDate = DateTime.Now.AddHours(20),
                    Complexity = 5,
                    CreatedDate = DateTime.Now
                }
            );
        }
    }
}
