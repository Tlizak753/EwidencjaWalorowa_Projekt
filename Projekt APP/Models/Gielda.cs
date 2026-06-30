using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("GIELDA")]
    public class Gielda
    {
        [Key]
        public int ID_Gieldy { get; set; } // [cite: 1073]

        [Required]
        [StringLength(100)]
        public string Nazwa_Gieldy { get; set; } // [cite: 1074]

        [Required]
        [StringLength(50)]
        public string Kraj { get; set; } // [cite: 1075]

        public virtual ICollection<Walor> Walory { get; set; }
    }
}