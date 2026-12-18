using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace technova_ecommerce.Models.Entities
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required, StringLength(150)]
        [Column("product_name")]
        [Display(Name = "Product")]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Column("description")]
        public string? Description { get; set; }

        [Range(0, 1_000_000)]
        [DataType(DataType.Currency)]
        [Column("stock_price", TypeName = "decimal(18,2)")]
        [Display(Name = "Price")]
        public decimal StockPrice { get; set; }

        [Range(0, 100_000)]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
        [Column("category_id")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
    }

}
