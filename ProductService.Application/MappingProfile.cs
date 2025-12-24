using AutoMapper;
using ProductService.Domain;

namespace ProductService.Application
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductResponseDto>();
            CreateMap<ProductDto, Product>();
            CreateMap<ProductDto, Product>();
        }

    }
}
