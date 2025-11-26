using System;
using System.Collections.Generic;

namespace SalesSuite.Domain.Entities;

public class Venta
{
    public int Id { get; set; }
    [cite: 66]
    public DateTime Fecha { get; set; } = DateTime.UtcNow; [cite: 67]
    public int ClienteId { get; set; }
    [cite: 68]
    public Cliente Cliente { get; set; } = default!; // Relación [cite: 69]
    public decimal Total { get; set; }
    [cite: 70]
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>(); // [cite: 71]
}

public class DetalleVenta
{
    public int Id { get; set; }
    [cite: 75]
    public int VentaId { get; set; }
    [cite: 76]
    public Venta Venta { get; set; } = default!; // Relación [cite: 77]
    public int ProductoId { get; set; }
    [cite: 78]
    public Producto Producto { get; set; } = default!; // Relación [cite: 79]
    public int Cantidad { get; set; }
    [cite: 80]
    public decimal PrecioUnitario { get; set; }
    [cite: 81]
    [cite_start] public decimal Subtotal => Cantidad * PrecioUnitario; [cite: 82]
}