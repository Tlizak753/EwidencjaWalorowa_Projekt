using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("POZYCJA_PORTFELA")]
    public class PozycjaPortfela
    {
        [Key]
        [Column("ID_Portfela", Order = 0)]
        public int ID_Portfela { get; set; } // [cite: 1102, 1105]

        [Key]
        [Column("ID_Waloru", Order = 1)]
        public int ID_Waloru { get; set; } // [cite: 1103, 1105]

        [Column(TypeName = "decimal")]
        public decimal Ilosc_Jednostek { get; set; } // [cite: 1104]

        [ForeignKey("ID_Portfela")]
        public virtual Portfel Portfel { get; set; } // [cite: 1106]

        [ForeignKey("ID_Waloru")]
        public virtual Walor Walor { get; set; } // [cite: 1107]
    }
}