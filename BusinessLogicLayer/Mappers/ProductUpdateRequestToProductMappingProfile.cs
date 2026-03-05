using AutoMapper;
using ProductsMicroService.API.BusinessLogicLayer.DTO;
using ProductsMicroService.API.DataAccessLayer.Entities;

namespace ProductsMicroService.API.BusinessLogicLayer.Mappers;   
    

    public class ProductUpdateRequestToProductMappingProfile : Profile
    {
        public ProductUpdateRequestToProductMappingProfile()
        {
            CreateMap<ProductUpdateRequest, Product>()            
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.StockQuantity))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductID));    
        }
    }
