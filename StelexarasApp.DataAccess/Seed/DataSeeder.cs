using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StelexarasApp.Library.Models.Atoma;

namespace StelexarasApp.DataAccess.Seed;

public static class DataSeeder
{
    private static List<Tomeas> GetTomeis() =>
    [
        new Tomeas { Name = "A" },
        new Tomeas { Name = "B" },
    ];

    private static List<Koinotita> GetKoinotites(Dictionary<string, Tomeas> tomeis) =>
    [
        new Koinotita { Name = "Δωδεκάνησα", Hlikia = HlikiaKoinotitas.Mikra, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Κυκλάδες", Hlikia = HlikiaKoinotitas.Megala, Tomeas = tomeis["A"] },
        new Koinotita { Name = "Μακεδονία", Hlikia = HlikiaKoinotitas.Mesaia, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Κύπρος", Hlikia = HlikiaKoinotitas.Megala, Tomeas = tomeis["A"] },
        new Koinotita { Name = "Ήπειρος", Hlikia = HlikiaKoinotitas.Sxoli, Tomeas = tomeis["A"] },
        new Koinotita { Name = "Θράκη", Hlikia = HlikiaKoinotitas.Megala, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Στερεά", Hlikia = HlikiaKoinotitas.Mesaia, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Κρήτη", Hlikia = HlikiaKoinotitas.Mesaia, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Εύβοια", Hlikia = HlikiaKoinotitas.Megala, Tomeas = tomeis["A"] },
        new Koinotita { Name = "Θεσσαλία", Hlikia = HlikiaKoinotitas.Mesaia, Tomeas = tomeis["A"] },
        new Koinotita { Name = "Νησιά", Hlikia = HlikiaKoinotitas.Mikra, Tomeas = tomeis["B"] },
        new Koinotita { Name = "Πελοπόννησος", Hlikia = HlikiaKoinotitas.Mesaia, Tomeas = tomeis["A"] },
    ];

    private static List<Skini> GetSkines(Dictionary<string, Koinotita> koinotites) =>
    [
        new Skini { Name = "Ρόδος", Sex = Sex.Female, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Κως", Sex = Sex.Male, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Κάλυμνος", Sex = Sex.Female, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Πάτμος", Sex = Sex.Male, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Λέρος", Sex = Sex.Female, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Σύμη", Sex = Sex.Male, Koinotita = koinotites["Δωδεκάνησα"] },
        new Skini { Name = "Αλεξανδρούπολη", Sex = Sex.Female, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Κομοτηνή", Sex = Sex.Male, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Ξάνθη", Sex = Sex.Female, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Ορεστιάδα", Sex = Sex.Male, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Σουφλί", Sex = Sex.Female, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Διδυμότειχο", Sex = Sex.Male, Koinotita = koinotites["Θράκη"] },
        new Skini { Name = "Χανιά", Sex = Sex.Female, Koinotita = koinotites["Κρήτη"] },
        new Skini { Name = "Ρέθυμνο", Sex = Sex.Male, Koinotita = koinotites["Κρήτη"] },
        new Skini { Name = "Ηράκλειο", Sex = Sex.Female, Koinotita = koinotites["Κρήτη"] },
        new Skini { Name = "Κνωσσός", Sex = Sex.Male, Koinotita = koinotites["Κρήτη"] },
        new Skini { Name = "Θεσσαλονίκη", Sex = Sex.Female, Koinotita = koinotites["Μακεδονία"] },
        new Skini { Name = "Καβάλα", Sex = Sex.Male, Koinotita = koinotites["Μακεδονία"] },
        new Skini { Name = "Δράμα", Sex = Sex.Female, Koinotita = koinotites["Μακεδονία"] },
        new Skini { Name = "Σέρρες", Sex = Sex.Male, Koinotita = koinotites["Μακεδονία"] },
        new Skini { Name = "Κοζάνη", Sex = Sex.Female, Koinotita = koinotites["Μακεδονία"] },
        new Skini { Name = "Θάσος", Sex = Sex.Female, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Ικαρία", Sex = Sex.Male, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Δήλος", Sex = Sex.Female, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Ζάκυνθος", Sex = Sex.Male, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Χίος", Sex = Sex.Female, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Ψαρά", Sex = Sex.Male, Koinotita = koinotites["Νησιά"] },
        new Skini { Name = "Άμφισσα", Sex = Sex.Male, Koinotita = koinotites["Στερεά"] },
        new Skini { Name = "Αθήνα", Sex = Sex.Female, Koinotita = koinotites["Στερεά"] },
        new Skini { Name = "Θήβα", Sex = Sex.Male, Koinotita = koinotites["Στερεά"] },
        new Skini { Name = "Μεσολόγγι", Sex = Sex.Male, Koinotita = koinotites["Στερεά"] },
        new Skini { Name = "Αιδηψός", Sex = Sex.Female, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Ιστιαία", Sex = Sex.Male, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Κύμη", Sex = Sex.Male, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Κάρυστος", Sex = Sex.Female, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Χαλκίδα", Sex = Sex.Female, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Ερέτρια", Sex = Sex.Female, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Ψαχνά", Sex = Sex.Male, Koinotita = koinotites["Εύβοια"] },
        new Skini { Name = "Ιωάννινα", Sex = Sex.Female, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Άρτα", Sex = Sex.Male, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Ζάλογγο", Sex = Sex.Female, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Σούλι", Sex = Sex.Male, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Πίνδος", Sex = Sex.Female, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Κορυτσά", Sex = Sex.Male, Koinotita = koinotites["Ήπειρος"] },
        new Skini { Name = "Λάρισα", Sex = Sex.Female, Koinotita = koinotites["Θεσσαλία"] },
        new Skini { Name = "Βόλος", Sex = Sex.Male, Koinotita = koinotites["Θεσσαλία"] },
        new Skini { Name = "Τρίκαλα", Sex = Sex.Female, Koinotita = koinotites["Θεσσαλία"] },
        new Skini { Name = "Λαμία", Sex = Sex.Male, Koinotita = koinotites["Θεσσαλία"] },
        new Skini { Name = "Νάξος", Sex = Sex.Female, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Πάρος", Sex = Sex.Male, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Θήρα", Sex = Sex.Female, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Ίος", Sex = Sex.Male, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Σύρος", Sex = Sex.Female, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Τήνος", Sex = Sex.Male, Koinotita = koinotites["Κυκλάδες"] },
        new Skini { Name = "Λευκωσία", Sex = Sex.Female, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Λεμεσός", Sex = Sex.Male, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Παραλίμνι", Sex = Sex.Female, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Πενταδάκτυλος", Sex = Sex.Female, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Λάρνακα", Sex = Sex.Female, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Πάφος", Sex = Sex.Male, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Αμμόχωστος", Sex = Sex.Female, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Κερύνεια", Sex = Sex.Male, Koinotita = koinotites["Κύπρος"] },
        new Skini { Name = "Μυκήνες", Sex = Sex.Female, Koinotita = koinotites["Πελοπόννησος"] },
        new Skini { Name = "Ναύπλιο", Sex = Sex.Male, Koinotita = koinotites["Πελοπόννησος"] },
        new Skini { Name = "Τρίπολη", Sex = Sex.Female, Koinotita = koinotites["Πελοπόννησος"] },
        new Skini { Name = "Σπάρτη", Sex = Sex.Male, Koinotita = koinotites["Πελοπόννησος"] },
        new Skini { Name = "Πάτρα", Sex = Sex.Female, Koinotita = koinotites["Πελοπόννησος"] },
    ];

    private static List<Anwtatos> GetArxigoi() =>
    [
        new Anwtatos { FirstName = "Παυλος", LastName = "Ισαρης", Tel = "6902000001", Age = 35, Sex = Sex.Male, Thesi = Thesi.Anwtatos},
        new Anwtatos { FirstName = "Μιχαηλ", LastName = "Μαζαρης", Tel = "6901000002", Age = 37, Sex = Sex.Male, Thesi = Thesi.Anwtatos},
    ];

    private static List<Tomearxis> GetTomearxes(Dictionary<string, Tomeas> tomeis) =>
    [
        new Tomearxis { FirstName = "Χρύσα", LastName = "Ζωγραφίδη", Tel = "6900000001", Age = 30, PlaceName = "A", Sex = Sex.Female, Thesi = Thesi.Tomearxis, Tomeas = tomeis["A"] },
        new Tomearxis { FirstName = "Ελπίδα", LastName = "Κλειδή", Tel = "6900000002", Age = 25, PlaceName = "B", Sex = Sex.Female, Thesi = Thesi.Tomearxis, Tomeas = tomeis["B"] },
    ];

    private static List<Ekpaideutis> GetEkpaideutes() =>
    [
        new Ekpaideutis { FirstName = "Γιωργος", LastName = "Δημόπουλος", Tel = "6900000121", Age = 32, PlaceName = "Ήπειρος", Sex = Sex.Male, Thesi = Thesi.Ekpaideutis},
        new Ekpaideutis { FirstName = "Χριστινα", LastName = "Μπουρα", Tel = "6900021001", Age = 30, PlaceName = "Ήπειρος", Sex = Sex.Female, Thesi = Thesi.Ekpaideutis },
        new Ekpaideutis { FirstName = "Βενε", LastName = "Καναβελα", Tel = "6900002201", Age = 30, PlaceName = "Ήπειρος", Sex = Sex.Male, Thesi = Thesi.Ekpaideutis },
        new Ekpaideutis { FirstName = "Γιωργος", LastName = "Αργυρακης", Tel = "6900011002", Age = 32, PlaceName = "Ήπειρος", Sex = Sex.Female, Thesi = Thesi.Ekpaideutis },
    ];

    private static List<Koinotarxis> GetKoinotarxes(Dictionary<string, Koinotita> koinotites) =>
    [
        new Koinotarxis { FirstName = "Νίκος", LastName = "Παπαδόπουλος", Tel = "6910000001", Age = 23, PlaceName = "Δωδεκάνησα", Sex = Sex.Male, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Δωδεκάνησα"] },
        new Koinotarxis { FirstName = "Μαρία", LastName = "Οικονόμου", Tel = "6910000002", Age = 24, PlaceName = "Κυκλάδες", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Κυκλάδες"] },
        new Koinotarxis { FirstName = "Κώστας", LastName = "Αθανασίου", Tel = "6910000003", Age = 25, PlaceName = "Μακεδονία", Sex = Sex.Male, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Μακεδονία"] },
        new Koinotarxis { FirstName = "Ελένη", LastName = "Μακρή", Tel = "6910000004", Age = 26, PlaceName = "Κύπρος", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Κύπρος"] },
        new Koinotarxis { FirstName = "Κατερίνα", LastName = "Χριστοδούλου", Tel = "6910000006", Age = 24, PlaceName = "Θράκη", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Θράκη"] },
        new Koinotarxis { FirstName = "Γιάννης", LastName = "Γεωργίου", Tel = "6910000007", Age = 25, PlaceName = "Στερεά", Sex = Sex.Male, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Στερεά"] },
        new Koinotarxis { FirstName = "Σοφία", LastName = "Βασιλείου", Tel = "6910000008", Age = 26, PlaceName = "Κρήτη", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Κρήτη"] },
        new Koinotarxis { FirstName = "Παναγιώτης", LastName = "Δημητρίου", Tel = "6910000009", Age = 23, PlaceName = "Εύβοια", Sex = Sex.Male, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Εύβοια"] },
        new Koinotarxis { FirstName = "Αναστασία", LastName = "Παππά", Tel = "6910000010", Age = 24, PlaceName = "Θεσσαλία", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Θεσσαλία"] },
        new Koinotarxis { FirstName = "Βασίλης", LastName = "Λαμπρόπουλος", Tel = "6910000011", Age = 25, PlaceName = "Νησιά", Sex = Sex.Male, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Νησιά"] },
        new Koinotarxis { FirstName = "Δήμητρα", LastName = "Παπαδοπούλου", Tel = "6910000012", Age = 26, PlaceName = "Πελοπόννησος", Sex = Sex.Female, Thesi = Thesi.Koinotarxis, Koinotita = koinotites["Πελοπόννησος"] },
    ];

    private static List<Omadarxis> GetOmadarxes(Dictionary<string, Skini> skines) =>
    [
        new Omadarxis { FirstName = "Γεωργία", LastName = "Αθανασίου", Tel = "6920000001", Age = 18, PlaceName = "Ρόδος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ρόδος"] },
        new Omadarxis { FirstName = "Αλέξανδρος", LastName = "Παπανικολάου", Tel = "6920000002", Age = 19, PlaceName = "Κως", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κως"] },
        new Omadarxis { FirstName = "Χριστίνα", LastName = "Σταθοπούλου", Tel = "6920000003", Age = 20, PlaceName = "Κάλυμνος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Κάλυμνος"] },
        new Omadarxis { FirstName = "Χρήστος", LastName = "Αλεξίου", Tel = "6920000004", Age = 21, PlaceName = "Πάτμος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Πάτμος"] },
        new Omadarxis { FirstName = "Ιωάννα", LastName = "Γεωργίου", Tel = "6920000005", Age = 18, PlaceName = "Λέρος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Λέρος"] },
        new Omadarxis { FirstName = "Θανάσης", LastName = "Αντωνίου", Tel = "6920000006", Age = 19, PlaceName = "Σύμη", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Σύμη"] },
        new Omadarxis { FirstName = "Βασιλική", LastName = "Δημητρίου", Tel = "6920000007", Age = 20, PlaceName = "Αλεξανδρούπολη", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Αλεξανδρούπολη"] },
        new Omadarxis { FirstName = "Μιχάλης", LastName = "Κωνσταντίνου", Tel = "6920000008", Age = 21, PlaceName = "Κομοτηνή", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κομοτηνή"] },
        new Omadarxis { FirstName = "Αγγελική", LastName = "Λαμπροπούλου", Tel = "6920000009", Age = 18, PlaceName = "Ξάνθη", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ξάνθη"] },
        new Omadarxis { FirstName = "Σπύρος", LastName = "Καραγιάννης", Tel = "6920000010", Age = 19, PlaceName = "Ορεστιάδα", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ορεστιάδα"] },
        new Omadarxis { FirstName = "Νεφέλη", LastName = "Παπανικολάου", Tel = "6920000011", Age = 20, PlaceName = "Σουφλί", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Σουφλί"] },
        new Omadarxis { FirstName = "Στέλιος", LastName = "Νικολάου", Tel = "6920000012", Age = 21, PlaceName = "Διδυμότειχο", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Διδυμότειχο"] },
        new Omadarxis { FirstName = "Δανάη", LastName = "Αλεξίου", Tel = "6920000013", Age = 18, PlaceName = "Χανιά", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Χανιά"] },
        new Omadarxis { FirstName = "Άγγελος", LastName = "Ιωάννου", Tel = "6920000014", Age = 19, PlaceName = "Ρέθυμνο", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ρέθυμνο"] },
        new Omadarxis { FirstName = "Ειρήνη", LastName = "Αντωνίου", Tel = "6920000015", Age = 20, PlaceName = "Ηράκλειο", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ηράκλειο"] },
        new Omadarxis { FirstName = "Πέτρος", LastName = "Πετρίδης", Tel = "6920000016", Age = 21, PlaceName = "Κνωσσός", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κνωσσός"] },
        new Omadarxis { FirstName = "Αθηνά", LastName = "Κωνσταντίνου", Tel = "6920000017", Age = 18, PlaceName = "Θεσσαλονίκη", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Θεσσαλονίκη"] },
        new Omadarxis { FirstName = "Λευτέρης", LastName = "Οικονόμου", Tel = "6920000018", Age = 19, PlaceName = "Καβάλα", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Καβάλα"] },
        new Omadarxis { FirstName = "Ζωή", LastName = "Καραγιάννη", Tel = "6920000019", Age = 20, PlaceName = "Δράμα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Δράμα"] },
        new Omadarxis { FirstName = "Μάνος", LastName = "Μακρής", Tel = "6920000020", Age = 21, PlaceName = "Σέρρες", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Σέρρες"] },
        new Omadarxis { FirstName = "Μυρτώ", LastName = "Νικολάου", Tel = "6920000021", Age = 18, PlaceName = "Κοζάνη", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Κοζάνη"] },
        new Omadarxis { FirstName = "Μαρία", LastName = "Ιωάννου", Tel = "6920000022", Age = 19, PlaceName = "Θάσος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Θάσος"] },
        new Omadarxis { FirstName = "Γιώργος", LastName = "Χριστοδούλου", Tel = "6920000023", Age = 20, PlaceName = "Ικαρία", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ικαρία"] },
        new Omadarxis { FirstName = "Ελένη", LastName = "Πετρίδου", Tel = "6920000024", Age = 21, PlaceName = "Δήλος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Δήλος"] },
        new Omadarxis { FirstName = "Νίκος", LastName = "Βασιλείου", Tel = "6920000025", Age = 18, PlaceName = "Ζάκυνθος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ζάκυνθος"] },
        new Omadarxis { FirstName = "Κατερίνα", LastName = "Οικονόμου", Tel = "6920000026", Age = 19, PlaceName = "Χίος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Χίος"] },
        new Omadarxis { FirstName = "Κώστας", LastName = "Παππάς", Tel = "6920000027", Age = 20, PlaceName = "Ψαρά", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ψαρά"] },
        new Omadarxis { FirstName = "Δημήτρης", LastName = "Παπαδόπουλος", Tel = "6920000028", Age = 21, PlaceName = "Άμφισσα", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Άμφισσα"] },
        new Omadarxis { FirstName = "Σοφία", LastName = "Μακρή", Tel = "6920000029", Age = 18, PlaceName = "Αθήνα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Αθήνα"] },
        new Omadarxis { FirstName = "Γιάννης", LastName = "Αθανασίου", Tel = "6920000030", Age = 19, PlaceName = "Θήβα", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Θήβα"] },
        new Omadarxis { FirstName = "Παναγιώτης", LastName = "Σταθόπουλος", Tel = "6920000031", Age = 20, PlaceName = "Μεσολόγγι", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Μεσολόγγι"] },
        new Omadarxis { FirstName = "Αναστασία", LastName = "Χριστοδούλου", Tel = "6920000032", Age = 21, PlaceName = "Αιδηψός", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Αιδηψός"] },
        new Omadarxis { FirstName = "Βασίλης", LastName = "Γεωργίου", Tel = "6920000033", Age = 18, PlaceName = "Ιστιαία", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ιστιαία"] },
        new Omadarxis { FirstName = "Αλέξανδρος", LastName = "Δημητρίου", Tel = "6920000034", Age = 19, PlaceName = "Κύμη", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κύμη"] },
        new Omadarxis { FirstName = "Δήμητρα", LastName = "Βασιλείου", Tel = "6920000035", Age = 20, PlaceName = "Κάρυστος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Κάρυστος"] },
        new Omadarxis { FirstName = "Γεωργία", LastName = "Παππά", Tel = "6920000036", Age = 21, PlaceName = "Χαλκίδα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Χαλκίδα"] },
        new Omadarxis { FirstName = "Χριστίνα", LastName = "Παπαδοπούλου", Tel = "6920000037", Age = 18, PlaceName = "Ερέτρια", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ερέτρια"] },
        new Omadarxis { FirstName = "Χρήστος", LastName = "Λαμπρόπουλος", Tel = "6920000038", Age = 19, PlaceName = "Ψαχνά", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ψαχνά"] },
        new Omadarxis { FirstName = "Ιωάννα", LastName = "Αθανασίου", Tel = "6920000039", Age = 20, PlaceName = "Ιωάννινα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ιωάννινα"] },
        new Omadarxis { FirstName = "Θανάσης", LastName = "Παπανικολάου", Tel = "6920000040", Age = 21, PlaceName = "Άρτα", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Άρτα"] },
        new Omadarxis { FirstName = "Βασιλική", LastName = "Σταθοπούλου", Tel = "6920000041", Age = 18, PlaceName = "Ζάλογγο", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Ζάλογγο"] },
        new Omadarxis { FirstName = "Μιχάλης", LastName = "Αλεξίου", Tel = "6920000042", Age = 19, PlaceName = "Σούλι", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Σούλι"] },
        new Omadarxis { FirstName = "Αγγελική", LastName = "Γεωργίου", Tel = "6920000043", Age = 20, PlaceName = "Πίνδος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Πίνδος"] },
        new Omadarxis { FirstName = "Σπύρος", LastName = "Αντωνίου", Tel = "6920000044", Age = 21, PlaceName = "Κορυτσά", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κορυτσά"] },
        new Omadarxis { FirstName = "Νεφέλη", LastName = "Δημητρίου", Tel = "6920000045", Age = 18, PlaceName = "Λάρισα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Λάρισα"] },
        new Omadarxis { FirstName = "Στέλιος", LastName = "Κωνσταντίνου", Tel = "6920000046", Age = 19, PlaceName = "Βόλος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Βόλος"] },
        new Omadarxis { FirstName = "Δανάη", LastName = "Λαμπροπούλου", Tel = "6920000047", Age = 20, PlaceName = "Τρίκαλα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Τρίκαλα"] },
        new Omadarxis { FirstName = "Άγγελος", LastName = "Καραγιάννης", Tel = "6920000048", Age = 21, PlaceName = "Λαμία", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Λαμία"] },
        new Omadarxis { FirstName = "Ειρήνη", LastName = "Παπανικολάου", Tel = "6920000049", Age = 18, PlaceName = "Νάξος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Νάξος"] },
        new Omadarxis { FirstName = "Πέτρος", LastName = "Νικολάου", Tel = "6920000050", Age = 19, PlaceName = "Πάρος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Πάρος"] },
        new Omadarxis { FirstName = "Αθηνά", LastName = "Αλεξίου", Tel = "6920000051", Age = 20, PlaceName = "Θήρα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Θήρα"] },
        new Omadarxis { FirstName = "Λευτέρης", LastName = "Ιωάννου", Tel = "6920000052", Age = 21, PlaceName = "Ίος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ίος"] },
        new Omadarxis { FirstName = "Ζωή", LastName = "Αντωνίου", Tel = "6920000053", Age = 18, PlaceName = "Σύρος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Σύρος"] },
        new Omadarxis { FirstName = "Μάνος", LastName = "Πετρίδης", Tel = "6920000054", Age = 19, PlaceName = "Τήνος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Τήνος"] },
        new Omadarxis { FirstName = "Μυρτώ", LastName = "Κωνσταντίνου", Tel = "6920000055", Age = 20, PlaceName = "Λευκωσία", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Λευκωσία"] },
        new Omadarxis { FirstName = "Γιώργος", LastName = "Οικονόμου", Tel = "6920000056", Age = 21, PlaceName = "Λεμεσός", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Λεμεσός"] },
        new Omadarxis { FirstName = "Μαρία", LastName = "Καραγιάννη", Tel = "6920000057", Age = 18, PlaceName = "Παραλίμνι", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Παραλίμνι"] },
        new Omadarxis { FirstName = "Ελένη", LastName = "Νικολάου", Tel = "6920000058", Age = 19, PlaceName = "Πενταδάκτυλος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Πενταδάκτυλος"] },
        new Omadarxis { FirstName = "Κατερίνα", LastName = "Ιωάννου", Tel = "6920000059", Age = 20, PlaceName = "Λάρνακα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Λάρνακα"] },
        new Omadarxis { FirstName = "Νίκος", LastName = "Μακρής", Tel = "6920000060", Age = 21, PlaceName = "Πάφος", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Πάφος"] },
        new Omadarxis { FirstName = "Σοφία", LastName = "Πετρίδου", Tel = "6920000061", Age = 18, PlaceName = "Αμμόχωστος", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Αμμόχωστος"] },
        new Omadarxis { FirstName = "Κώστας", LastName = "Χριστοδούλου", Tel = "6920000062", Age = 19, PlaceName = "Κερύνεια", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Κερύνεια"] },
        new Omadarxis { FirstName = "Αναστασία", LastName = "Οικονόμου", Tel = "6920000063", Age = 20, PlaceName = "Μυκήνες", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Μυκήνες"] },
        new Omadarxis { FirstName = "Δημήτρης", LastName = "Βασιλείου", Tel = "6920000064", Age = 21, PlaceName = "Ναύπλιο", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Ναύπλιο"] },
        new Omadarxis { FirstName = "Δήμητρα", LastName = "Μακρή", Tel = "6920000065", Age = 18, PlaceName = "Τρίπολη", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Τρίπολη"] },
        new Omadarxis { FirstName = "Γιάννης", LastName = "Παππάς", Tel = "6920000066", Age = 19, PlaceName = "Σπάρτη", Sex = Sex.Male, Thesi = Thesi.Omadarxis, Skini = skines["Σπάρτη"] },
        new Omadarxis { FirstName = "Γεωργία", LastName = "Χριστοδούλου", Tel = "6920000067", Age = 20, PlaceName = "Πάτρα", Sex = Sex.Female, Thesi = Thesi.Omadarxis, Skini = skines["Πάτρα"] },
    ];
    public static async Task SeedAsync(AppDbContext appDbContext, ILogger logger)
    {
        await SeedPlaces(appDbContext, logger);
        await SeedStaff(appDbContext, logger);
        await SeedParents(appDbContext, logger);
        await SeedChildren(appDbContext, logger);
    }

    private static async Task SeedParents(AppDbContext appDbContext, ILogger logger)
    {
        var existingParents = await appDbContext.Parents.ToDictionaryAsync(p => p.AFM);
        var newParents = GetParents().Where(c => !existingParents.ContainsKey(c.LastName)).ToList();
        appDbContext.Parents.AddRange(newParents);
        var added = await appDbContext.SaveChangesAsync();
        logger.LogInformation("Seeding Parents: {Count} records added.", added);
    }

    private static async Task SeedChildren(AppDbContext appDbContext, ILogger logger)
    {
        var existingChildren = await appDbContext.Children.ToDictionaryAsync(c => c.LastName);
        var newChildren = GetChildren().Where(c => !existingChildren.ContainsKey(c.LastName)).ToList();
        appDbContext.Children.AddRange(newChildren);
        var added = await appDbContext.SaveChangesAsync();
        logger.LogInformation("Seeding children: {Count} records added.", added);
    }

    private static async Task SeedStaff(AppDbContext appDbContext, ILogger logger)
    {
        var tomeis = await appDbContext.Tomeis.ToDictionaryAsync(t => t.Name);
        var koinotites = await appDbContext.Koinotites.ToDictionaryAsync(k => k.Name);
        var skines = await appDbContext.Skines.ToDictionaryAsync(s => s.Name);

        var tomearxes = await appDbContext.Tomearxes.Select(t => t.Tel).ToHashSetAsync();
        appDbContext.Tomearxes.AddRange(GetTomearxes(tomeis)
            .Where(t => !tomearxes.Contains(t.Tel) && t.Tomeas.TomearxisId == null));

        var koinotarxes = await appDbContext.Koinotarxes.Select(k => k.Tel).ToHashSetAsync();
        appDbContext.Koinotarxes.AddRange(GetKoinotarxes(koinotites)
            .Where(k => !koinotarxes.Contains(k.Tel) && k.Koinotita.KoinotarxisId == null));

        var omadarxes = await appDbContext.Omadarxes.Select(o => o.Tel).ToHashSetAsync();
        appDbContext.Omadarxes.AddRange(GetOmadarxes(skines)
            .Where(o => !omadarxes.Contains(o.Tel) && o.Skini.OmadarxisId == null));

        var anwteroi = await appDbContext.Anwtata.Select(a => a.Tel).ToHashSetAsync();
        appDbContext.Anwtata.AddRange(GetArxigoi()
            .Where(a => !anwteroi.Contains(a.Tel) && a.Thesi == Thesi.Anwtatos));

        var ekpaideutes = await appDbContext.Ekpaideutes.Select(e => e.Tel).ToHashSetAsync();
        appDbContext.Ekpaideutes.AddRange(GetEkpaideutes().Where(e => !ekpaideutes.Contains(e.Tel)));

        var added = await appDbContext.SaveChangesAsync();
        logger.LogInformation("Seeding staff: {Count} records added.", added);
    }

    private static async Task SeedPlaces(AppDbContext appDbContext, ILogger logger)
    {
        var existingTomeis = await appDbContext.Tomeis.ToDictionaryAsync(t => t.Name);
        var newTomeis = GetTomeis().Where(t => !existingTomeis.ContainsKey(t.Name)).ToList();
        foreach (var tomeas in newTomeis)
        {
            appDbContext.Tomeis.Add(tomeas);
            existingTomeis[tomeas.Name] = tomeas;
        }

        var existingKoinotites = await appDbContext.Koinotites.ToDictionaryAsync(k => k.Name);
        var newKoinotites = GetKoinotites(existingTomeis).Where(k => !existingKoinotites.ContainsKey(k.Name)).ToList();
        foreach (var koinotita in newKoinotites)
        {
            appDbContext.Koinotites.Add(koinotita);
            existingKoinotites[koinotita.Name] = koinotita;
        }

        var existingSkines = await appDbContext.Skines.Select(s => s.Name).ToHashSetAsync();
        var newSkines = GetSkines(existingKoinotites).Where(s => !existingSkines.Contains(s.Name)).ToList();
        appDbContext.Skines.AddRange(newSkines);

        var added = await appDbContext.SaveChangesAsync();
        logger.LogInformation("Seeding: {Count} records added.", added);
    }

    private static List<Parent> GetParents() =>
    [
        new Parent { LastName = "Dimolos", FirstName ="Georg", AFM ="1231554", Phone = "1231231231", Age = 55, Id =2 },
        new Parent { LastName = "Dimolou", FirstName ="Christi", AFM ="1235565", Phone = "123123131", Age = 45, Id =1 },
    ];

    private static List<Child> GetChildren() =>
    [
        new Child { LastName = "Dimolou", FirstName ="Enxh", Age = 15 , ParentId = 1},
        new Child { LastName = "Dimolou", FirstName ="Smirni", Age = 14 , ParentId = 2},
    ];
}