using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaWeb_Backend.Models;

[Table("Usuario")] 
public class Usuario
{
    [Key]
    public int idUsuario { get; set; }
    public string nombresUsuario { get; set; } = string.Empty;
    public string apellidosUsuario { get; set; } = string.Empty;
    public string tipoDoc { get; set; } = string.Empty;
    public string numDoc { get; set; } = string.Empty;
    public string userName { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string status { get; set; } = string.Empty;
    public string genero { get; set; } = string.Empty;
    public DateTime fechaUltimoLogin { get; set; }
    public DateTime fechaCreacion { get; set; }
    public string perfil { get; set; } = string.Empty;
    public string foto { get; set; } = string.Empty;
}