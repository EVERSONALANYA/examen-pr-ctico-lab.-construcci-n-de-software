using SalesSuite.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace SalesSuite.Domain.Contracts;

[cite_start] public interface IUnitOfWork : IAsyncDisposable[cite: 95]
{
    IGenericRepository<Producto> Productos { get; }
[cite: 97]
IGenericRepository<Cliente> Clientes { get; }
[cite: 98]
IGenericRepository<Venta> Ventas { get; }
[cite: 99]
IGenericRepository<DetalleVenta> Detalles { get; }
[cite: 100]
[cite_start] Task<int> CommitAsync(); [cite: 101]
}