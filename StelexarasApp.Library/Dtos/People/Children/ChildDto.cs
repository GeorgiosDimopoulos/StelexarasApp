
namespace StelexarasApp.Library.Dtos.People.Children;

public record ChildDtoBase
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int Age { get; set; }
    public Sex Sex { get; set; }
    public bool IsOnLeave { get; set; }
    public bool IsGone { get; set; }
    public string HouseName { get; set; } = string.Empty;
    public string ParentTel { get; set; } = null!;
    public ChildType ChildType { get; set; }
}

public record CreateChildRequest : ChildDtoBase { }

public record UpdateChildRequest : ChildDtoBase { }

public record ChildResponse : ChildDtoBase
{
    public int Id { get; set; }
}