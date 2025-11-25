using AutoMapper;
using EUC.Assignment.Contracts.Dtos;
using EUC.Assignment.Server.Storage.Entities;

namespace EUC.Assignment.Server.Mapper;

public class ContactFormProfile : Profile
{
    public ContactFormProfile()
    {
        CreateMap<ContactFormDto, ContactFormEntry>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
