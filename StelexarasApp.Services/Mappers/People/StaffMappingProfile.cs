using AutoMapper;

namespace StelexarasApp.Services.Mappers.People;

public class StaffMappingProfile : Profile
{
    public StaffMappingProfile()
    {
        CreateMap<StaffDtoBase, Omadarxis>().ReverseMap();

        CreateMap<CreateStaffRequest, Omadarxis>()
            .IncludeBase<StaffDtoBase, Omadarxis>();

        CreateMap<UpdateStaffRequest, Omadarxis>()
            .IncludeBase<StaffDtoBase, Omadarxis>();

        CreateMap<StaffResponse, Omadarxis>()
            .IncludeBase<StaffDtoBase, Omadarxis>()
            .ReverseMap();

        CreateMap<StaffDtoBase, Koinotarxis>().ReverseMap();

        CreateMap<CreateStaffRequest, Koinotarxis>()
            .IncludeBase<StaffDtoBase, Koinotarxis>();

        CreateMap<UpdateStaffRequest, Koinotarxis>()
            .IncludeBase<StaffDtoBase, Koinotarxis>();

        CreateMap<StaffResponse, Koinotarxis>()
            .IncludeBase<StaffDtoBase, Koinotarxis>()
            .ReverseMap();

        CreateMap<StaffDtoBase, Tomearxis>().ReverseMap();

        CreateMap<CreateStaffRequest, Tomearxis>()
            .IncludeBase<StaffDtoBase, Tomearxis>();

        CreateMap<UpdateStaffRequest, Tomearxis>()
            .IncludeBase<StaffDtoBase, Tomearxis>();

        CreateMap<StaffResponse, Tomearxis>()
            .IncludeBase<StaffDtoBase, Tomearxis>()
            .ReverseMap();

        CreateMap<StaffDtoBase, Ekpaideutis>().ReverseMap();

        CreateMap<CreateStaffRequest, Ekpaideutis>()
            .IncludeBase<StaffDtoBase, Ekpaideutis>();

        CreateMap<UpdateStaffRequest, Ekpaideutis>()
            .IncludeBase<StaffDtoBase, Ekpaideutis>();

        CreateMap<StaffResponse, Ekpaideutis>()
            .IncludeBase<StaffDtoBase, Ekpaideutis>()
            .ReverseMap();
    }
}
