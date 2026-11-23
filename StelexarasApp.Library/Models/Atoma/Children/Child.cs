using System.ComponentModel.DataAnnotations;

namespace StelexarasApp.Library.Models.Atoma.Children;

public class Child : IPerson
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int ParentId { get; set; } = 0;
    public Parent Parent { get; set; } = null!;

    [Key]
    public int Id { get; set; }
    public int Age { get; set; }
    public bool IsOnLeave { get; set; }
    public bool IsGone { get; set; }
    public Sex Sex { get; set; }
    public ChildType ChildType { get; set; }
    public int SkiniId { get; set; }

    public Skini Skini { get; set; } = null!;
}

public enum ChildType
{
    Ekpaideuomenos = 0,
    Kataskinotis = 1
}
