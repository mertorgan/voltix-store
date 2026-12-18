using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VoltixStore.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public ICollection<Order>? Orders { get; set; }
    }
}