using System.ComponentModel.DataAnnotations;

namespace VoltixStore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı boş bırakılamaz.")]
        [StringLength(60, ErrorMessage = "Kategori adı en fazla 60 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}