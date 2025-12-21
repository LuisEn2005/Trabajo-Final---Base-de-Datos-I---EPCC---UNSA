using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Categoria")] 
public class Categoria
{
    [Key]
    public int idCategoria { get; set; }
    public string nombreCategoria { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public DateTime? fechaRegistro { get; set; }
    public DateTime? fechaLog { get; set; }
}