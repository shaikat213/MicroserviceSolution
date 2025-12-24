using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Application.DTOs;

namespace OrderService.Application.Interfaces
{
    public interface IProductClient
    {
        Task<ProductDto?> GetProductByIdAsync(int productId);
    }
}
