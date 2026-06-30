using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt_APP.Models
{
    [Table("NOTOWANIE")]
    public class Notowanie
    {
        [Key]
        public int ID_Notowania { get; set; } // [cite: 1111]

        public int ID_Waloru { get; set; } // [cite: 1112]

        [Required]
        public DateTime Data { get; set; } // [cite: 1113]

        [Required]
        public TimeSpan Godzina { get; set; } // [cite: 1114]

        [Column(TypeName = "decimal")]
        public decimal Cena_Otwarcia { get; set; } // [cite: 1115]

        [Column(TypeName = "decimal")]
        public decimal Cena_Zamkniecia { get; set; } // [cite: 1116]

        [Column(TypeName = "decimal")]
        public decimal Cena_Max { get; set; } // [cite: 1117]

        [Column(TypeName = "decimal")]
        public decimal Cena_Min { get; set; } // [cite: 1118]

        public int Wolumen { get; set; } // [cite: 1119]
        public int ID_Pracownika { get; set; } // [cite: 1120]

        [ForeignKey("ID_Waloru")]
        public virtual Walor Walor { get; set; } // [cite: 1121]

        [ForeignKey("ID_Pracownika")]
        public virtual Pracownik Pracownik { get; set; } // [cite: 1122]
    }
}