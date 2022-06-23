using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMatt.Models
{
    [Table("registro")]
    public class Registro
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Column("cc_ingreso")]
        [Display(Name = "Empleado")]
        public int CcIngreso { get; set; }

        [Column("vehiculo_ingreso")]
        [Display(Name = "Placa Vehiculo")]
        public string VehiculoIngreso { get; set; }

        [Column("fecha_ingreso")]
        [Display(Name = "Fecha de Ingreso")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaIngreso { get; set; }

        [Column("hora_ingreso")]
        [Display(Name = "Hora de Ingreso")]
        [DataType(DataType.Time)]
        
        public TimeSpan HoraIngreso { get; set; }

        [Column("fecha_salida")]
        [Display(Name = "Fecha de Salida")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaSalida { get; set; }

        [Column("hora_salida")]
        [Display(Name = "Hora de Salida")]
        [DataType(DataType.Time)]
        
        public TimeSpan HoraSalida { get; set; } = System.TimeSpan.MinValue;

        [Column("celda_ingreso")]
        [Display(Name ="Número Parqueadero")]
        public int Celda { get; set; }

    }
}
