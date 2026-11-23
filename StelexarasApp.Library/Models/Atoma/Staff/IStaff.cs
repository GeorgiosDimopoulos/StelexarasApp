using System.ComponentModel.DataAnnotations;

namespace StelexarasApp.Library.Models.Atoma.Staff;

public interface IStaff : IPerson
{
    string Tel { get; set; }
    Thesi Thesi { get; set; }
    string PlaceName { get; set; }
}

public enum Thesi
{
    None = 0,

    [Display(Name = "Ομαδάρχης")]
    Omadarxis = 1,
    
    [Display(Name = "Κοινοτάρχης")]
    Koinotarxis = 2,
    
    [Display(Name = "Τομεάρχης")]
    Tomearxis = 3,
    
    [Display(Name = "Εκπαιδευτής")] 
    Ekpaideutis = 4,

    [Display(Name = "Ανώτατος")] // arxhgos and uparxhgoi
    Anwtatos = 5,

    [Display(Name = "Ειδικό")]
    Eidiko = 6
}
