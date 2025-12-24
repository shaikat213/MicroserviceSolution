using AutoMapper;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain;

namespace OrderService.Application.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductClient _productClient;
        private readonly IMapper _mapper;
        public OrderService(IOrderRepository orderRepository, IProductClient productClient, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _productClient = productClient;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderResponseDto>>(orders);
        }

        public async Task<OrderResponseDto> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id)
                ?? throw new Exception("Order not found");

            return _mapper.Map<OrderResponseDto>(order);
        }

        public async Task CreateAsync(CreateOrderDto dto, string username)
        {
            // 🔍 Validate product from ProductService
            var product = await _productClient.GetProductByIdAsync(dto.ProductId);
            if (product == null)
                throw new Exception("Invalid product");

            var order = new Order
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = dto.Quantity,
                TotalPrice = product.Price * dto.Quantity,
                UserName = username
            };

            await _orderRepository.AddAsync(order);
            //await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(int id, UpdateOrderDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(id)
                ?? throw new Exception("Order not found");

            order.Quantity = dto.Quantity;
            order.TotalPrice = order.UnitPrice * dto.Quantity;

            _orderRepository.Update(order);
            //await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id)
                ?? throw new Exception("Order not found");

            _orderRepository.Remove(order);
            //await _unitOfWork.SaveAsync();
        }
    }
}
