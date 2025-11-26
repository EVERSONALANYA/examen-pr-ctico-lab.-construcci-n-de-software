using System.Linq;
using System.Threading.Tasks;

namespace SalesSuite.Domain.Contracts;

public interface IGenericRepository<T> where T : class
{
    [cite_start] Task<T?> GetByIdAsync(int id); [cite: 88]
    [cite_start] IQueryable<T> GetAll(); [cite: 89]
    [cite_start] Task AddAsync(T entity); [cite: 90]
    [cite_start] void Update(T entity); [cite: 91]
    [cite_start] void Remove(T entity); [cite: 92]
    [cite_start] Task<int> SaveChangesAsync(); [cite: 93]
}
