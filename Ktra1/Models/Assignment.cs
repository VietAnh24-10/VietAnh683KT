using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ktra1.Models
{
    public class Assignment
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey("Member")]
        public int MemberId { get; set; }

        [Required]
        [ForeignKey("Deadline")]
        public int DeadlineId { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        [Range(0, 3, ErrorMessage = "Trạng thái không hợp lệ")]
        public int Status { get; set; } // 0: Chưa làm, 1: Đang làm, 2: Đã nộp, 3: Bỏ cuộc

        [StringLength(500)]
        public string? Comment { get; set; }

        [Display(Name = "Ngày gán")]
        public DateTime AssignedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public Member? Member { get; set; }
        public Deadline? Deadline { get; set; }

        public string GetStatusDisplay()
        {
            return Status switch
            {
                0 => "Chưa làm",
                1 => "Đang làm",
                2 => "Đã nộp",
                3 => "Bỏ cuộc",
                _ => "Không xác định"
            };
        }
    }
}
