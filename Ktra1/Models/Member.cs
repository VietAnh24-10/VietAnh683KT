using System.ComponentModel.DataAnnotations;

namespace Ktra1.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mức độ hoảng loạn không được để trống")]
        [Range(1, 100, ErrorMessage = "Mức độ hoảng loạn phải từ 1 đến 100")]
        public int PanicLevel { get; set; }

        [Required(ErrorMessage = "Vai trò không được để trống")]
        [StringLength(50)]
        public string Role { get; set; } = "Member"; // "Leader" hoặc "Member"

        // Navigation property
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
