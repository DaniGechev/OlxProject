using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace olx.Data.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();
    }
}