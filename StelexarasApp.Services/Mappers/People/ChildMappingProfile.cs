using AutoMapper;

namespace StelexarasApp.Services.Mappers.People;

public class ChildMappingProfile : Profile
{
    public ChildMappingProfile()
    {
        CreateMap<Child, ChildResponse>()
            .ForMember(d => d.ParentTel, o => o.MapFrom(s => s.Parent != null ? s.Parent.Phone : string.Empty))
            .Include<Kataskinotis, ChildResponse>()
            .Include<Ekpaideuomenos, ChildResponse>();
        CreateMap<Kataskinotis, ChildResponse>();
        CreateMap<Ekpaideuomenos, ChildResponse>();

        CreateMap<CreateChildRequest, Kataskinotis>().ForChildRequestMembers();
        CreateMap<CreateChildRequest, Ekpaideuomenos>().ForChildRequestMembers();
        CreateMap<UpdateChildRequest, Child>().ForChildRequestMembers();
    }
}

internal static class ChildMappingExtensions
{
    public static IMappingExpression<TSource, TChild> ForChildRequestMembers<TSource, TChild>(
        this IMappingExpression<TSource, TChild> map)
        where TSource : ChildDtoBase
        where TChild : Child
    {
        return map
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.SkiniId, o => o.Ignore())
            .ForMember(d => d.Skini, o => o.Ignore())
            .ForMember(d => d.ParentId, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.MapFrom(s => new Parent { Phone = s.ParentTel.Trim() }));
    }
}
