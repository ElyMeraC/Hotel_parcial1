using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public class HabitacionesModel
    {
        public int Id { get; set; }
       // [Required(ErrorMessage = "campo requerido")]
        //public string habitacion_id { get; set; }

        [Required(ErrorMessage = "campo requerido")]
        [MinLength(3, ErrorMessage = "campo requerido")]
        [Display(Name = "Tipo de Habitacion")]
        public string tipo { get; set; }
        [Required(ErrorMessage = "campo requerido")]
        [MinLength(3, ErrorMessage = "campo requerido")]
        [Display(Name = "Precio por Noche")]
        public string precio { get; set; }

        [Required(ErrorMessage = "campo requerido")]
        [MinLength(3, ErrorMessage = "campo requerido")]
        [Display(Name = "Disponibilidad")]
        public string disponible { get; set; }

        // relaciones entre tablas 

        //[Display(Name = "Disponibilidad")]
        public int HuespedesModelId{ get; set; }
        public HuespedesModel HuespedesModel { get; set; }
    }
}
