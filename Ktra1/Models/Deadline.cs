using System.ComponentModel.DataAnnotations;

namespace Ktra1.Models
{
    public class Deadline
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [StringLength(200, ErrorMessage = "Tên công việc không được vượt quá 200 ký tự")]
        public string TaskName { get; set; } = string.Empty;

        [StringLength(int.MaxValue)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hạn chót không được để trống")]
        [CustomValidation(typeof(Deadline), nameof(ValidateDueDate))]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Độ phức tạp không được để trống")]
        [Range(1, 5, ErrorMessage = "Độ phức tạp phải từ 1 (Dễ ợt) đến 5 (Khóc thét)")]
        public int Complexity { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

        // Custom validation method
        public static ValidationResult? ValidateDueDate(DateTime dueDate, ValidationContext context)
        {
            if (dueDate < DateTime.Now)
            {
                return new ValidationResult("Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!");
            }
            return ValidationResult.Success;
        }
    }
}
