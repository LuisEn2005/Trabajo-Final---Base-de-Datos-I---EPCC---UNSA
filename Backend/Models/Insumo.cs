using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Insumo")] 
public class Insumo
{
    [Key]
    public int idInsumo { get; set; }
    public string nombreInsumo { get; set; } = string.Empty;
    public int precio { get; set; }
    public int cantidad { get; set; }
    public string descripcion { get; set; } = string.Empty;

    public int idUsuario { get; set; }    // FK
    public Usuario? Usuario { get; set; }  // navegación

    public DateTime fechaLog { get; set; }
    public DateTime fechaRegistro { get; set; }
}
