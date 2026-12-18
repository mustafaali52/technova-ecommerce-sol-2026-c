using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace technova_ecommerce.Models.Entities
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Vendor = "Vendor";
        public const string Public = "Public";
        public const string AdminOrVendor = Admin + "," + Vendor;
    }

    [Table("User")]
    public class User
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required, StringLength(50)]
        [Column("user_name")]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [Column("role")]
        public string Role { get; set; } = Roles.Public;

        [Required]
        [Column("hashed_password")]
        public string HashedPassword { get; set; } = string.Empty;
    }

}
