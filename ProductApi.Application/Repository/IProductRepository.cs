using CRNProductApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Application.Repository
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);

        Task<IEnumerable<Product>> GetAllAsync();

        Task AddAsync(Product product);

        void Update(Product product);

        void Delete(Product product);
    }
}
