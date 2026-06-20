using System.ComponentModel.DataAnnotations;

namespace _2526_2321050103_BaiThi.Models
{
    public class LopHoc
    {
        [Key] // Định nghĩa MaLop là Khóa Chính
        [Required(ErrorMessage = "Mã lớp không được để trống")]
        [Display(Name = "Mã lớp học")]
        public string MaLop { get; set; } = null!;

        [Required(ErrorMessage = "Tên lớp không được để trống")]
        [Display(Name = "Tên lớp học")]
        public string TenLop { get; set; } = null!;

        // Mối quan hệ: 1 Lớp học có thể có nhiều Sinh viên (Dùng tập hợp ICollection)
        public ICollection<Student>? Students { get; set; }
    }
}