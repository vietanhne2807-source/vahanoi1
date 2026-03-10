using System.ComponentModel.DataAnnotations;
namespace NGUYENTRANVIETANH.Models
{
    public class Ronaldo
    {
        public int RonaldoId { get; set; }
        public string? RonaldoName { get; set; }

        //Thuoc tinh dieu huong (1 Ronaldo co nhieu Product)
        public List<Product>? Products { get; set; }
    }
}