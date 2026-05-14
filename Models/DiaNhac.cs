using System.ComponentModel.DataAnnotations;

namespace ExamWeb_DangMinhNghia.Models
{
    public class DiaNhac
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Chưa nhập tựa CD")]
        [StringLength(250)]
        public string TuaCD { get; set; }

        [Required(ErrorMessage = "Chưa nhập tên ca sĩ")]
        [StringLength(50)]
        public string NgheSi { get; set; }

        public bool TrongNuoc { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá bán là số thực > 0")]
        public double GiaBan { get; set; }

        [Required]
        [Range(1, 200, ErrorMessage = "Số lượng từ 1 đến 200")]
        public int SoLuong { get; set; }
    }
}