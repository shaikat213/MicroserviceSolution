using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductService.Application.Interfaces;

namespace ProductService.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductDbContext _context;

        public IProductRepository Products { get; }

        public UnitOfWork(ProductDbContext context)
        {
            _context = context;
            Products = new ProductRepository(context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
