using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Cliente")]
public class Cliente
{
    [Key]
    public int idCliente { get; set; }
    public string nombresCliente { get; set; } = string.Empty;
    public string apellidosCliente { get; set; } = string.Empty;
    public string tipoDoc { get; set; } = string.Empty;
    public string numDoc { get; set; } = string.Empty;
    public string genero { get; set; } = string.Empty;
    public DateTime fechaNacimiento { get; set; }
    public string telefono { get; set; } = string.Empty;
    public string correo { get; set; } = string.Empty;
    public string direccion { get; set; } = string.Empty;
    public int compras { get; set; }
    public DateTime ultimaCompra { get; set; }
}