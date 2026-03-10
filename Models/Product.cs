using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NGUYENTRANVIETANH.Models
{
    public class Product
    {
        [Key]
        public int  ProductId { get; set; }
        [Required]
        public string? ProductName { get; set; }
        [Range(0.01,100000)]
        public decimal ProductionPrice { get; set; }
        public string? ProductDescription { get; set; }

        //Khoa ngoai
        [ForeignKey("ronaldo")]
        public int RonaldoId { get; set; }

        //Navigation property - Thuoc tinh dieu huong
        public Ronaldo? Ronaldo { get; set; }
    }
}
