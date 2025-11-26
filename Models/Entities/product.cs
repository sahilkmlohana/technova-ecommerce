using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace technova_ecommerce.Models.Entities
{
    [Table("Product")]
    public class product
    {
        [Column("product_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Column("product_name")]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Column("product_details")]
        [Display(Name = "Product Details")]
        public string ProductDetails { get; set; }

        [Column("stock_quantity")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }
    }
}
