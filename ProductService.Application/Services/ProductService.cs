using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProductService.Application.Interfaces;
using ProductService.Domain;
using Shared.Events;

namespace ProductService.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IProductEventPublisher _publisher;
        public ProductService(IProductRepository productRepository, IMapper mapper, IProductEventPublisher publisher)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _publisher = publisher;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task CreateAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _productRepository.AddAsync(product);
            //await _unitOfWork.SaveAsync();

            // 🔔 Publish event
            _publisher.Publish(product.Id, product.Name, product.Price);
        }

        public async Task UpdateAsync(int id, ProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            _mapper.Map(dto, product);
            _productRepository.Update(product);
            //await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            _productRepository.Remove(product);
            //await _unitOfWork.SaveAsync();
        }
    }
}
