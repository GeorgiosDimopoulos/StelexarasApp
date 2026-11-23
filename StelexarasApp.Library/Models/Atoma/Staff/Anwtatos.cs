using System.ComponentModel.DataAnnotations;

namespace StelexarasApp.Library.Models.Atoma.Staff
{
    public class Anwtatos : IStaff
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public Sex Sex { get; set; }
        public string Tel { get; set; } = string.Empty;
        public Thesi Thesi { get; set; } = Thesi.Anwtatos;
        public string PlaceName { get; set; } = string.Empty;
    }
}
