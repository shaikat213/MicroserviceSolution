using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Application.DTOs;

namespace OrderService.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderResponseDto>> GetAllAsync();
        Task<OrderResponseDto> GetByIdAsync(int id);
        Task CreateAsync(CreateOrderDto dto, string username);
        Task UpdateAsync(int id, UpdateOrderDto dto);
        Task DeleteAsync(int id);
    }
}
