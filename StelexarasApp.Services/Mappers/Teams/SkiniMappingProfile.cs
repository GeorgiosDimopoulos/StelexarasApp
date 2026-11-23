using AutoMapper;

namespace StelexarasApp.Services.Mappers.Teams;

public class SkiniMappingProfile : Profile
{
    public SkiniMappingProfile()
    {
        CreateMap<CreateSkiniRequest, Skini>()
          .ForMember(dest => dest.Id, opt => opt.Ignore())
          .ForMember(dest => dest.Omadarxis, opt => opt.Ignore())
          .ForMember(dest => dest.Children, opt => opt.Ignore())
          .ForMember(dest => dest.OmadarxisId, opt => opt.Ignore())
          .ForMember(dest => dest.Koinotita, opt => opt.MapFrom(src => new Koinotita { Id = src.KoinotitaId }));

        CreateMap<UpdateSkiniRequest, Skini>()
            .ForMember(dest => dest.Omadarxis, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.OmadarxisId, opt => opt.Ignore())
            .ForMember(dest => dest.Koinotita, opt => opt.MapFrom(src => new Koinotita { Id = src.KoinotitaId }));

        CreateMap<Skini, SkiniResponse>()
            .ForMember(dest => dest.ChildrenNumber, opt => opt.MapFrom(src => src.Children != null ? src.Children.Count : 0))
            .ForMember(dest => dest.OmadarxisName, opt => opt.MapFrom(src => src.Omadarxis != null ? $"{src.Omadarxis.LastName} {src.Omadarxis.FirstName}" : string.Empty))
            .ForMember(dest => dest.KoinotitaId, opt => opt.MapFrom(src => src.Koinotita != null ? src.Koinotita.Id : 0));
    }
}
