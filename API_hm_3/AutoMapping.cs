using AutoMapper;
using DTOs;
using Entities;
using DTOs;

namespace API_hm_3
{
    public class AutoMapping: Profile
    {
        public AutoMapping()
        {
            CreateMap<User, UserDTOResponse>();
            CreateMap<User, UserDTOResponseLogin>();
            CreateMap<UserDTORequest, User>();
            CreateMap<UserDTOLogin, User>();

            CreateMap<Product, ProductDTOResponse>();

            CreateMap<Category, CategoryDTOResponse>();

            CreateMap<OrderItemDTO, OrderItem>().ReverseMap();
            CreateMap<OrderDTORequest, Order>();
            CreateMap<Order, OrderDTOResponse>();
        }
    }
}
