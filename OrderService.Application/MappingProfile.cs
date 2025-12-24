using OrderService.Application.DTOs;
using OrderService.Domain;
using AutoMapper;

namespace OrderService.Application
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Order, OrderResponseDto>();
        }
    }
}
