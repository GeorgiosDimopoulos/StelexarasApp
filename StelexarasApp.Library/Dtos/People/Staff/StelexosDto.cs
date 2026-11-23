namespace StelexarasApp.Library.Dtos.People.Staff;

public record StaffDtoBase : IStelexosDto
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int Age { get; set; }
    public Sex Sex { get; set; }
    public string PlaceName { get; set; } = string.Empty;
    public string? Tel { get; set; }
    public Thesi Thesi { get; set; } = Thesi.None;
    public bool SeAdeia { get; set; }
}

public record CreateStaffRequest : StaffDtoBase { }

public record UpdateStaffRequest : StaffDtoBase { }

public record StaffResponse : StaffDtoBase
{
    public int Id { get; set; }
}