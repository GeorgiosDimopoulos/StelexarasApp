namespace StelexarasApp.Library.QueryParameters.People;

public class KoinotarxisQueryParameters : StaffQueryParameters
{
    public bool IncludeSkines { get; set; } = false;
    public bool IncludeOmadarxes { get; set; } = false;
    public bool IncludeTomeas { get; set; } = false;
}