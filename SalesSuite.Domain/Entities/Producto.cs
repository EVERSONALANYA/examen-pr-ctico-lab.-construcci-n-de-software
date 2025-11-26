namespace SalesSuite.Domain.Entities;

public class Producto
{
    public int Id { get; set; }
    [cite: 43]
    public string Codigo { get; set; } = default!; [cite: 44]
    public string Nombre { get; set; } = default!; [cite: 45]
    public string Categoria { get; set; } = default!; [cite: 46]
    public decimal PrecioUnitario { get; set; }
    [cite: 47]
    public int Stock { get; set; }
    [cite: 48]
    public bool Activo { get; set; } = true; [cite: 49]
}
