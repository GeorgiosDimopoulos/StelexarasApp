namespace StelexarasApp.Library.QueryParameters.People;

public class ChildQueryParameters
{
    public bool IncludeStaff { get; set; } = false;
    public bool IncludeHouse { get; set; } = false;

    public bool IsGone { get; set; } = false;
}
