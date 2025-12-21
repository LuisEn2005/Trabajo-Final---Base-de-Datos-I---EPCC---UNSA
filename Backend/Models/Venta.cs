using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Venta")] 
public class Venta
{
    [Key]
    public int idVenta { get; set; }

    public int codigo { get; set; }
    public DateTime fecha { get; set; }

    public int idCliente { get; set; }
    public Cliente? Cliente { get; set; }

    public int idUsuario { get; set; }
    public Usuario? Usuario { get; set; }

    public float impuesto { get; set; }
    public string metodoPago { get; set; } = string.Empty;
    public float descuento { get; set; }
    public float subTotal { get; set; }
    public float adicional { get; set; }
    public float total { get; set; }
    public string productos { get; set; } = string.Empty; // JSON probablemente
}
