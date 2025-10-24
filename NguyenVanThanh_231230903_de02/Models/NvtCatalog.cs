using System.ComponentModel.DataAnnotations;

namespace NguyenVanThanh_231230903_de02.Models
{
    public class NvtCatalog
    {
        [Key]
        public int hvtId { get; set; }
        [Required]
        public string? hvtCateName { get; set; }
        [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng {1} đến {2}.")]
        public decimal hvtCatePrice { get; set; }
        public int hvtCateQty { get; set; }
        public string? hvtPicture { get; set; }
        public bool hvtCateActive { get; set; }
    }
}
