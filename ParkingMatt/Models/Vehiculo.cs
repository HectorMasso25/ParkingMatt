using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace ParkingMatt.Models
{
    [Table("vehiculo")]
    public class Vehiculo
    {

       

        [Column("placa")]
        [Display(Name = "Placa Vehículo")]
        [Required]
        [Key]
        public string Placa { get; set; }

        //public virtual List<Vehiculo> VehiculoList { get; set; }
        [Column("tipo")]
        [Display(Name = "Tipo Vehículo")]
        [Required]
        [ForeignKey("tipo_vehiculo")]
        public int TipoId { get; set; }
        //public IEnumerable<SelectListItem> Tipo_Vehiculos { get; set; }

        [Column("propietario")]
        [Display(Name = "Propietario Vehículo")]
        [Required]
        [ForeignKey("empleado")]
        public int PropietarioId { get; set; }
        //public IEnumerable<SelectListItem> Empleados { get; set; }

        [Column("cilindraje")]
        [Display(Name = "Cilindarje Vehículo (MOTO)")]
        public int Cilindraje { get; set; }

        [Column("tiempos")]
        [Display(Name = "Tiempos Vehículo (MOTO)")]
        public int Tiempos { get; set; }

        [Column("modelo")]
        [Display(Name = "Modelo Vehículo (CARRO)")]
        public int Modelo { get; set; }

        [Column("num_puertas")]
        [Display(Name = "Número de Puertas Vehículo (CARRO)")]
        public int NumPuertas { get; set; }

        [Column("photo")]
        public string Photo { get; set; }

       /*public string NombreTipo { get; set; }
       public string NombreProp { get; set; }*/

    }
}
