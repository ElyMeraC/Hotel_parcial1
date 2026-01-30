using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public class HuespedesModel
    {
        public int id { get; set; }

        //public string huesped_id { get; set; }
        [Required (ErrorMessage= "nombre requerido")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
        public string Nombre { get; set; }

        [Required (ErrorMessage= "apellido requerido")]
        [MinLength(3, ErrorMessage = "El apellido debe tener al menos 3 caracteres")]
        public string Apellido { get; set; }
       
        [Required (ErrorMessage= "telefono requerido")]
       // [Phone(ErrorMessage = "El numero de telefono no es valido")]
        [MinLength (6,ErrorMessage = "El telefono debe tener al menos 6 caracteres")]
        public string Telefono { get; set; }


        [Required (ErrorMessage="Email requerido")]
        [MinLength (3,ErrorMessage="Email requerido")]
        public string Email { get; set; }
    }
}
