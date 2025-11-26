using System.Collections.Generic; // Necesario para la colección de Ventas (si la agregas)
// using System.Linq; // Opcional, dependiendo de si usas Linq aquí
// using System.Threading.Tasks; // Opcional

namespace SalesSuite.Domain.Entities; // [cite: 52]

[cite_start]
public class Cliente // Debe ser 'public' [cite: 53]
{
    public int Id { get; set; } // [cite: 55]
    public string Documento { get; set; } = default!; // [cite: 56]
    public string RazonSocial { get; set; } = default!; // [cite: 57]
    public string Direccion { get; set; } = default!; // [cite: 58]
    public string Telefono { get; set; } = default!; // [cite: 59]
    public bool Activo { get; set; } = true; // [cite: 60]

    // Opcional: Propiedad de navegación para las ventas del cliente
    // public ICollection<Venta> Ventas { get; set; } = new List<Venta>(); 
}
