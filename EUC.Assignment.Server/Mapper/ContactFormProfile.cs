using AutoMapper;
using EUC.Assignment.Contracts.Dtos;
using EUC.Assignment.Server.Storage.Entities;

namespace EUC.Assignment.Server.Mapper;

public class ContactFormProfile : Profile
{
    public ContactFormProfile()
    {
        CreateMap<ContactFormDto, ContactFormEntry>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.BirthNumber, opt => opt.MapFrom(src => src.BirthNumber))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Nationality, opt => opt.MapFrom(src => src.Nationality))
            .ForMember(dest => dest.HasGdprConsent, opt => opt.MapFrom(src => src.HasGdprConsent))
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
