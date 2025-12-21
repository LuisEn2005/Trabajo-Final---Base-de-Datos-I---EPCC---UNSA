using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Producto")]
public class Producto
{
    [Key]
    public int idProducto { get; set; }
    public string codigo { get; set; } = string.Empty;
    public string talla { get; set; } = string.Empty;
    public string color { get; set; } = string.Empty;
    public string material { get; set; } = string.Empty;
    public string taco { get; set; } = string.Empty;
    public int stock { get; set; }
    public int ventas { get; set; }
    public string imagen { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public DateTime fechaLog { get; set; }

    public int idUsuario { get; set; }
    public Usuario? Usuario { get; set; }

    public float precioCompra { get; set; }
    public float precioVenta { get; set; }
    public string ubicacion { get; set; } = string.Empty;
    public DateTime fichaRegistro { get; set; }

    public int idCategoria { get; set; }
    public Categoria? Categoria { get; set; }
}
