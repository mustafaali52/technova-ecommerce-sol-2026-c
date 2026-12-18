using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace technova_ecommerce.Models.Entities
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Required, StringLength(50)]
        [Column("first_name")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Column("last_name")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(200)]
        [Column("address")]
        public string? Address { get; set; }

        [Phone, StringLength(20)]
        [Column("phone_number")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
    }

}
