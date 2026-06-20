using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2526_2321050103_BaiThi.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Mã sinh viên")]
        public string StudentCode { get; set; } = null!;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = null!;

        
        [Display(Name = "Mã lớp")]
        public string MaLop { get; set; } = null!;

        [ForeignKey("MaLop")]
        public LopHoc? LopHoc { get; set; } 
    }
}