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
        // AFM is the parent's natural key (like Name for places, Tel for staff)
        var existingAfms = await appDbContext.Parents.Select(p => p.AFM).ToHashSetAsync();
        var newParents = GetParents().Where(p => !existingAfms.Contains(p.AFM)).ToList();
        appDbContext.Parents.AddRange(newParents);
        var added = await appDbContext.SaveChangesAsync();
        logger.LogInformation("Seeding parents: {Count} records added.", added);
    }

    private static async Task SeedChildren(AppDbContext appDbContext, ILogger logger)
    {
        var parents = await appDbContext.Parents.ToDictionaryAsync(p => p.AFM);
        var skines = await appDbContext.Skines.ToDictionaryAsync(s => s.Name);

        var existing = await appDbContext.Children.Select(c => c.FirstName + "|" + c.LastName + "|" + c.Parent.AFM).ToHashSetAsync();
        var newChildren = GetChildren(parents, skines).Where(c => !existing.Contains(c.FirstName + "|" + c.LastName + "|" + c.Parent.AFM)).ToList();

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
        new Parent { FirstName = "Αντώνης", LastName = "Ραφαηλίδης", Sex = Sex.Male, Age = 36, Phone = "6930000001", AFM = "100000001" },
        new Parent { FirstName = "Παρασκευή", LastName = "Σαββίδου", Sex = Sex.Female, Age = 37, Phone = "6930000002", AFM = "100000002" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Τσακίρης", Sex = Sex.Male, Age = 38, Phone = "6930000003", AFM = "100000003" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Μαυρίδου", Sex = Sex.Female, Age = 39, Phone = "6930000004", AFM = "100000004" },
        new Parent { FirstName = "Αριστείδης", LastName = "Ζαφειρίου", Sex = Sex.Male, Age = 40, Phone = "6930000005", AFM = "100000005" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Κουτσούκου", Sex = Sex.Female, Age = 41, Phone = "6930000006", AFM = "100000006" },
        new Parent { FirstName = "Ηρακλής", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 42, Phone = "6930000007", AFM = "100000007" },
        new Parent { FirstName = "Φανή", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 43, Phone = "6930000008", AFM = "100000008" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Λιάπης", Sex = Sex.Male, Age = 44, Phone = "6930000009", AFM = "100000009" },
        new Parent { FirstName = "Ασπασία", LastName = "Ρήγα", Sex = Sex.Female, Age = 45, Phone = "6930000010", AFM = "100000010" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Φραγκιαδάκης", Sex = Sex.Male, Age = 46, Phone = "6930000011", AFM = "100000011" },
        new Parent { FirstName = "Ξανθή", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 47, Phone = "6930000012", AFM = "100000012" },
        new Parent { FirstName = "Αντώνης", LastName = "Μπακάλης", Sex = Sex.Male, Age = 48, Phone = "6930000013", AFM = "100000013" },
        new Parent { FirstName = "Παρασκευή", LastName = "Σιδηροπούλου", Sex = Sex.Female, Age = 49, Phone = "6930000014", AFM = "100000014" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Χατζηγεωργίου", Sex = Sex.Male, Age = 36, Phone = "6930000015", AFM = "100000015" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Βλάχου", Sex = Sex.Female, Age = 37, Phone = "6930000016", AFM = "100000016" },
        new Parent { FirstName = "Αριστείδης", LastName = "Κεχαγιάς", Sex = Sex.Male, Age = 38, Phone = "6930000017", AFM = "100000017" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Ντόκου", Sex = Sex.Female, Age = 39, Phone = "6930000018", AFM = "100000018" },
        new Parent { FirstName = "Ηρακλής", LastName = "Γαλάνης", Sex = Sex.Male, Age = 40, Phone = "6930000019", AFM = "100000019" },
        new Parent { FirstName = "Φανή", LastName = "Πανταζή", Sex = Sex.Female, Age = 41, Phone = "6930000020", AFM = "100000020" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Θεοχάρης", Sex = Sex.Male, Age = 42, Phone = "6930000021", AFM = "100000021" },
        new Parent { FirstName = "Ασπασία", LastName = "Καλογεράκη", Sex = Sex.Female, Age = 43, Phone = "6930000022", AFM = "100000022" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Αργυρίου", Sex = Sex.Male, Age = 44, Phone = "6930000023", AFM = "100000023" },
        new Parent { FirstName = "Ξανθή", LastName = "Μουστάκα", Sex = Sex.Female, Age = 45, Phone = "6930000024", AFM = "100000024" },
        new Parent { FirstName = "Αντώνης", LastName = "Ζερβός", Sex = Sex.Male, Age = 46, Phone = "6930000025", AFM = "100000025" },
        new Parent { FirstName = "Παρασκευή", LastName = "Κοντού", Sex = Sex.Female, Age = 47, Phone = "6930000026", AFM = "100000026" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Ψαρράς", Sex = Sex.Male, Age = 48, Phone = "6930000027", AFM = "100000027" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Λυκούδη", Sex = Sex.Female, Age = 49, Phone = "6930000028", AFM = "100000028" },
        new Parent { FirstName = "Αριστείδης", LastName = "Τσολάκης", Sex = Sex.Male, Age = 36, Phone = "6930000029", AFM = "100000029" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Σκουλά", Sex = Sex.Female, Age = 37, Phone = "6930000030", AFM = "100000030" },
        new Parent { FirstName = "Ηρακλής", LastName = "Δρόσος", Sex = Sex.Male, Age = 38, Phone = "6930000031", AFM = "100000031" },
        new Parent { FirstName = "Φανή", LastName = "Μελά", Sex = Sex.Female, Age = 39, Phone = "6930000032", AFM = "100000032" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Νταλάκας", Sex = Sex.Male, Age = 40, Phone = "6930000033", AFM = "100000033" },
        new Parent { FirstName = "Ασπασία", LastName = "Φιλίππου", Sex = Sex.Female, Age = 41, Phone = "6930000034", AFM = "100000034" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Ευθυμίου", Sex = Sex.Male, Age = 42, Phone = "6930000035", AFM = "100000035" },
        new Parent { FirstName = "Ξανθή", LastName = "Χριστάκη", Sex = Sex.Female, Age = 43, Phone = "6930000036", AFM = "100000036" },
        new Parent { FirstName = "Αντώνης", LastName = "Μανωλάκης", Sex = Sex.Male, Age = 44, Phone = "6930000037", AFM = "100000037" },
        new Parent { FirstName = "Παρασκευή", LastName = "Ρούσσου", Sex = Sex.Female, Age = 45, Phone = "6930000038", AFM = "100000038" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Σπανός", Sex = Sex.Male, Age = 46, Phone = "6930000039", AFM = "100000039" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Κατσαρού", Sex = Sex.Female, Age = 47, Phone = "6930000040", AFM = "100000040" },
        new Parent { FirstName = "Αριστείδης", LastName = "Μπαλτάς", Sex = Sex.Male, Age = 48, Phone = "6930000041", AFM = "100000041" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Γκίκα", Sex = Sex.Female, Age = 49, Phone = "6930000042", AFM = "100000042" },
        new Parent { FirstName = "Ηρακλής", LastName = "Τσιρίγος", Sex = Sex.Male, Age = 36, Phone = "6930000043", AFM = "100000043" },
        new Parent { FirstName = "Φανή", LastName = "Λαζαρίδου", Sex = Sex.Female, Age = 37, Phone = "6930000044", AFM = "100000044" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Χαλκιάς", Sex = Sex.Male, Age = 38, Phone = "6930000045", AFM = "100000045" },
        new Parent { FirstName = "Ασπασία", LastName = "Βαρβέρη", Sex = Sex.Female, Age = 39, Phone = "6930000046", AFM = "100000046" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Σαρρής", Sex = Sex.Male, Age = 40, Phone = "6930000047", AFM = "100000047" },
        new Parent { FirstName = "Ξανθή", LastName = "Πατσή", Sex = Sex.Female, Age = 41, Phone = "6930000048", AFM = "100000048" },
        new Parent { FirstName = "Αντώνης", LastName = "Κυπραίος", Sex = Sex.Male, Age = 42, Phone = "6930000049", AFM = "100000049" },
        new Parent { FirstName = "Παρασκευή", LastName = "Αναγνώστου", Sex = Sex.Female, Age = 43, Phone = "6930000050", AFM = "100000050" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Ραφαηλίδης", Sex = Sex.Male, Age = 44, Phone = "6930000051", AFM = "100000051" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Σαββίδου", Sex = Sex.Female, Age = 45, Phone = "6930000052", AFM = "100000052" },
        new Parent { FirstName = "Αριστείδης", LastName = "Τσακίρης", Sex = Sex.Male, Age = 46, Phone = "6930000053", AFM = "100000053" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Μαυρίδου", Sex = Sex.Female, Age = 47, Phone = "6930000054", AFM = "100000054" },
        new Parent { FirstName = "Ηρακλής", LastName = "Ζαφειρίου", Sex = Sex.Male, Age = 48, Phone = "6930000055", AFM = "100000055" },
        new Parent { FirstName = "Φανή", LastName = "Κουτσούκου", Sex = Sex.Female, Age = 49, Phone = "6930000056", AFM = "100000056" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 36, Phone = "6930000057", AFM = "100000057" },
        new Parent { FirstName = "Ασπασία", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 37, Phone = "6930000058", AFM = "100000058" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Λιάπης", Sex = Sex.Male, Age = 38, Phone = "6930000059", AFM = "100000059" },
        new Parent { FirstName = "Ξανθή", LastName = "Ρήγα", Sex = Sex.Female, Age = 39, Phone = "6930000060", AFM = "100000060" },
        new Parent { FirstName = "Αντώνης", LastName = "Φραγκιαδάκης", Sex = Sex.Male, Age = 40, Phone = "6930000061", AFM = "100000061" },
        new Parent { FirstName = "Παρασκευή", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 41, Phone = "6930000062", AFM = "100000062" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Μπακάλης", Sex = Sex.Male, Age = 42, Phone = "6930000063", AFM = "100000063" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Σιδηροπούλου", Sex = Sex.Female, Age = 43, Phone = "6930000064", AFM = "100000064" },
        new Parent { FirstName = "Αριστείδης", LastName = "Χατζηγεωργίου", Sex = Sex.Male, Age = 44, Phone = "6930000065", AFM = "100000065" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Βλάχου", Sex = Sex.Female, Age = 45, Phone = "6930000066", AFM = "100000066" },
        new Parent { FirstName = "Ηρακλής", LastName = "Κεχαγιάς", Sex = Sex.Male, Age = 46, Phone = "6930000067", AFM = "100000067" },
        new Parent { FirstName = "Φανή", LastName = "Ντόκου", Sex = Sex.Female, Age = 47, Phone = "6930000068", AFM = "100000068" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Γαλάνης", Sex = Sex.Male, Age = 48, Phone = "6930000069", AFM = "100000069" },
        new Parent { FirstName = "Ασπασία", LastName = "Πανταζή", Sex = Sex.Female, Age = 49, Phone = "6930000070", AFM = "100000070" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Θεοχάρης", Sex = Sex.Male, Age = 36, Phone = "6930000071", AFM = "100000071" },
        new Parent { FirstName = "Ξανθή", LastName = "Καλογεράκη", Sex = Sex.Female, Age = 37, Phone = "6930000072", AFM = "100000072" },
        new Parent { FirstName = "Αντώνης", LastName = "Αργυρίου", Sex = Sex.Male, Age = 38, Phone = "6930000073", AFM = "100000073" },
        new Parent { FirstName = "Παρασκευή", LastName = "Μουστάκα", Sex = Sex.Female, Age = 39, Phone = "6930000074", AFM = "100000074" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Ζερβός", Sex = Sex.Male, Age = 40, Phone = "6930000075", AFM = "100000075" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Κοντού", Sex = Sex.Female, Age = 41, Phone = "6930000076", AFM = "100000076" },
        new Parent { FirstName = "Αριστείδης", LastName = "Ψαρράς", Sex = Sex.Male, Age = 42, Phone = "6930000077", AFM = "100000077" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Λυκούδη", Sex = Sex.Female, Age = 43, Phone = "6930000078", AFM = "100000078" },
        new Parent { FirstName = "Ηρακλής", LastName = "Τσολάκης", Sex = Sex.Male, Age = 44, Phone = "6930000079", AFM = "100000079" },
        new Parent { FirstName = "Φανή", LastName = "Σκουλά", Sex = Sex.Female, Age = 45, Phone = "6930000080", AFM = "100000080" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Δρόσος", Sex = Sex.Male, Age = 46, Phone = "6930000081", AFM = "100000081" },
        new Parent { FirstName = "Ασπασία", LastName = "Μελά", Sex = Sex.Female, Age = 47, Phone = "6930000082", AFM = "100000082" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Νταλάκας", Sex = Sex.Male, Age = 48, Phone = "6930000083", AFM = "100000083" },
        new Parent { FirstName = "Ξανθή", LastName = "Φιλίππου", Sex = Sex.Female, Age = 49, Phone = "6930000084", AFM = "100000084" },
        new Parent { FirstName = "Αντώνης", LastName = "Ευθυμίου", Sex = Sex.Male, Age = 36, Phone = "6930000085", AFM = "100000085" },
        new Parent { FirstName = "Παρασκευή", LastName = "Χριστάκη", Sex = Sex.Female, Age = 37, Phone = "6930000086", AFM = "100000086" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Μανωλάκης", Sex = Sex.Male, Age = 38, Phone = "6930000087", AFM = "100000087" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Ρούσσου", Sex = Sex.Female, Age = 39, Phone = "6930000088", AFM = "100000088" },
        new Parent { FirstName = "Αριστείδης", LastName = "Σπανός", Sex = Sex.Male, Age = 40, Phone = "6930000089", AFM = "100000089" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Κατσαρού", Sex = Sex.Female, Age = 41, Phone = "6930000090", AFM = "100000090" },
        new Parent { FirstName = "Ηρακλής", LastName = "Μπαλτάς", Sex = Sex.Male, Age = 42, Phone = "6930000091", AFM = "100000091" },
        new Parent { FirstName = "Φανή", LastName = "Γκίκα", Sex = Sex.Female, Age = 43, Phone = "6930000092", AFM = "100000092" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Τσιρίγος", Sex = Sex.Male, Age = 44, Phone = "6930000093", AFM = "100000093" },
        new Parent { FirstName = "Ασπασία", LastName = "Λαζαρίδου", Sex = Sex.Female, Age = 45, Phone = "6930000094", AFM = "100000094" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Χαλκιάς", Sex = Sex.Male, Age = 46, Phone = "6930000095", AFM = "100000095" },
        new Parent { FirstName = "Ξανθή", LastName = "Βαρβέρη", Sex = Sex.Female, Age = 47, Phone = "6930000096", AFM = "100000096" },
        new Parent { FirstName = "Αντώνης", LastName = "Σαρρής", Sex = Sex.Male, Age = 48, Phone = "6930000097", AFM = "100000097" },
        new Parent { FirstName = "Παρασκευή", LastName = "Πατσή", Sex = Sex.Female, Age = 49, Phone = "6930000098", AFM = "100000098" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Κυπραίος", Sex = Sex.Male, Age = 36, Phone = "6930000099", AFM = "100000099" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Αναγνώστου", Sex = Sex.Female, Age = 37, Phone = "6930000100", AFM = "100000100" },
        new Parent { FirstName = "Αριστείδης", LastName = "Ραφαηλίδης", Sex = Sex.Male, Age = 38, Phone = "6930000101", AFM = "100000101" },
        new Parent { FirstName = "Θεοδώρα", LastName = "Σαββίδου", Sex = Sex.Female, Age = 39, Phone = "6930000102", AFM = "100000102" },
        new Parent { FirstName = "Ηρακλής", LastName = "Τσακίρης", Sex = Sex.Male, Age = 40, Phone = "6930000103", AFM = "100000103" },
        new Parent { FirstName = "Φανή", LastName = "Μαυρίδου", Sex = Sex.Female, Age = 41, Phone = "6930000104", AFM = "100000104" },
        new Parent { FirstName = "Γεράσιμος", LastName = "Ζαφειρίου", Sex = Sex.Male, Age = 42, Phone = "6930000105", AFM = "100000105" },
        new Parent { FirstName = "Ασπασία", LastName = "Κουτσούκου", Sex = Sex.Female, Age = 43, Phone = "6930000106", AFM = "100000106" },
        new Parent { FirstName = "Τριαντάφυλλος", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 44, Phone = "6930000107", AFM = "100000107" },
        new Parent { FirstName = "Ξανθή", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 45, Phone = "6930000108", AFM = "100000108" },
        new Parent { FirstName = "Αντώνης", LastName = "Λιάπης", Sex = Sex.Male, Age = 46, Phone = "6930000109", AFM = "100000109" },
        new Parent { FirstName = "Παρασκευή", LastName = "Ρήγα", Sex = Sex.Female, Age = 47, Phone = "6930000110", AFM = "100000110" },
        new Parent { FirstName = "Ευάγγελος", LastName = "Φραγκιαδάκης", Sex = Sex.Male, Age = 48, Phone = "6930000111", AFM = "100000111" },
        new Parent { FirstName = "Χρυσούλα", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 49, Phone = "6930000112", AFM = "100000112" },
    ];

    // Linked by navigation: Parent by AFM, Skini by name (no manual Ids)
    private static List<Child> GetChildren(Dictionary<string, Parent> parents, Dictionary<string, Skini> skines) =>
    [
        new Child { FirstName = "Ελένη", LastName = "Ραφαηλίδη", Sex = Sex.Female, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000001"], Skini = skines["Ρόδος"] },
        new Child { FirstName = "Μαρίνα", LastName = "Σαββίδου", Sex = Sex.Female, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000002"], Skini = skines["Ρόδος"] },
        new Child { FirstName = "Άρης", LastName = "Σαββίδης", Sex = Sex.Male, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000002"], Skini = skines["Κως"] },
        new Child { FirstName = "Νικόλας", LastName = "Τσακίρης", Sex = Sex.Male, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000003"], Skini = skines["Κως"] },
        new Child { FirstName = "Φωτεινή", LastName = "Μαυρίδου", Sex = Sex.Female, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000004"], Skini = skines["Κάλυμνος"] },
        new Child { FirstName = "Ιφιγένεια", LastName = "Ζαφειρίου", Sex = Sex.Female, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000005"], Skini = skines["Κάλυμνος"] },
        new Child { FirstName = "Στέφανος", LastName = "Κουτσούκος", Sex = Sex.Male, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000006"], Skini = skines["Πάτμος"] },
        new Child { FirstName = "Φίλιππος", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000007"], Skini = skines["Πάτμος"] },
        new Child { FirstName = "Δέσποινα", LastName = "Ανδρεάδου", Sex = Sex.Female, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000007"], Skini = skines["Λέρος"] },
        new Child { FirstName = "Ευτυχία", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000008"], Skini = skines["Λέρος"] },
        new Child { FirstName = "Οδυσσέας", LastName = "Λιάπης", Sex = Sex.Male, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000009"], Skini = skines["Σύμη"] },
        new Child { FirstName = "Ορέστης", LastName = "Ρήγας", Sex = Sex.Male, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000010"], Skini = skines["Σύμη"] },
        new Child { FirstName = "Λυδία", LastName = "Φραγκιαδάκη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000011"], Skini = skines["Αλεξανδρούπολη"] },
        new Child { FirstName = "Αλεξάνδρα", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000012"], Skini = skines["Αλεξανδρούπολη"] },
        new Child { FirstName = "Λουκάς", LastName = "Τζαννετάκης", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000012"], Skini = skines["Κομοτηνή"] },
        new Child { FirstName = "Μάριος", LastName = "Μπακάλης", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000013"], Skini = skines["Κομοτηνή"] },
        new Child { FirstName = "Ραλλού", LastName = "Σιδηροπούλου", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000014"], Skini = skines["Ξάνθη"] },
        new Child { FirstName = "Θάλεια", LastName = "Χατζηγεωργίου", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000015"], Skini = skines["Ξάνθη"] },
        new Child { FirstName = "Ηλίας", LastName = "Βλάχος", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000016"], Skini = skines["Ορεστιάδα"] },
        new Child { FirstName = "Αντώνης", LastName = "Κεχαγιάς", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000017"], Skini = skines["Ορεστιάδα"] },
        new Child { FirstName = "Κατερίνα", LastName = "Κεχαγιά", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000017"], Skini = skines["Σουφλί"] },
        new Child { FirstName = "Ναταλία", LastName = "Ντόκου", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000018"], Skini = skines["Σουφλί"] },
        new Child { FirstName = "Θοδωρής", LastName = "Γαλάνης", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000019"], Skini = skines["Διδυμότειχο"] },
        new Child { FirstName = "Γιώργος", LastName = "Πανταζής", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000020"], Skini = skines["Διδυμότειχο"] },
        new Child { FirstName = "Ευαγγελία", LastName = "Θεοχάρη", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000021"], Skini = skines["Χανιά"] },
        new Child { FirstName = "Ροδάνθη", LastName = "Καλογεράκη", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000022"], Skini = skines["Χανιά"] },
        new Child { FirstName = "Μιχάλης", LastName = "Καλογεράκης", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000022"], Skini = skines["Ρέθυμνο"] },
        new Child { FirstName = "Παύλος", LastName = "Αργυρίου", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000023"], Skini = skines["Ρέθυμνο"] },
        new Child { FirstName = "Πολυξένη", LastName = "Μουστάκα", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000024"], Skini = skines["Ηράκλειο"] },
        new Child { FirstName = "Ζωή", LastName = "Ζερβού", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000025"], Skini = skines["Ηράκλειο"] },
        new Child { FirstName = "Ραφαήλ", LastName = "Κοντός", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000026"], Skini = skines["Κνωσσός"] },
        new Child { FirstName = "Τάσος", LastName = "Ψαρράς", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000027"], Skini = skines["Κνωσσός"] },
        new Child { FirstName = "Αρετή", LastName = "Ψαρρά", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000027"], Skini = skines["Θεσσαλονίκη"] },
        new Child { FirstName = "Σταυρούλα", LastName = "Λυκούδη", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000028"], Skini = skines["Θεσσαλονίκη"] },
        new Child { FirstName = "Χάρης", LastName = "Τσολάκης", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000029"], Skini = skines["Καβάλα"] },
        new Child { FirstName = "Λάμπρος", LastName = "Σκουλάς", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000030"], Skini = skines["Καβάλα"] },
        new Child { FirstName = "Καλλιόπη", LastName = "Δρόσου", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000031"], Skini = skines["Δράμα"] },
        new Child { FirstName = "Χαρά", LastName = "Μελά", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000032"], Skini = skines["Δράμα"] },
        new Child { FirstName = "Δανιήλ", LastName = "Μελάς", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000032"], Skini = skines["Σέρρες"] },
        new Child { FirstName = "Αχιλλέας", LastName = "Νταλάκας", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000033"], Skini = skines["Σέρρες"] },
        new Child { FirstName = "Ηλέκτρα", LastName = "Φιλίππου", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000034"], Skini = skines["Κοζάνη"] },
        new Child { FirstName = "Μελίνα", LastName = "Ευθυμίου", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000035"], Skini = skines["Κοζάνη"] },
        new Child { FirstName = "Νεφέλη", LastName = "Χριστάκη", Sex = Sex.Female, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000036"], Skini = skines["Θάσος"] },
        new Child { FirstName = "Ελένη", LastName = "Μανωλάκη", Sex = Sex.Female, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000037"], Skini = skines["Θάσος"] },
        new Child { FirstName = "Ιάσονας", LastName = "Μανωλάκης", Sex = Sex.Male, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000037"], Skini = skines["Ικαρία"] },
        new Child { FirstName = "Περικλής", LastName = "Ρούσσος", Sex = Sex.Male, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000038"], Skini = skines["Ικαρία"] },
        new Child { FirstName = "Μαρίνα", LastName = "Σπανού", Sex = Sex.Female, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000039"], Skini = skines["Δήλος"] },
        new Child { FirstName = "Φωτεινή", LastName = "Κατσαρού", Sex = Sex.Female, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000040"], Skini = skines["Δήλος"] },
        new Child { FirstName = "Σωτήρης", LastName = "Μπαλτάς", Sex = Sex.Male, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000041"], Skini = skines["Ζάκυνθος"] },
        new Child { FirstName = "Άρης", LastName = "Γκίκας", Sex = Sex.Male, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000042"], Skini = skines["Ζάκυνθος"] },
        new Child { FirstName = "Ιφιγένεια", LastName = "Γκίκα", Sex = Sex.Female, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000042"], Skini = skines["Χίος"] },
        new Child { FirstName = "Δέσποινα", LastName = "Τσιρίγου", Sex = Sex.Female, Age = 8, ChildType = ChildType.Kataskinotis, Parent = parents["100000043"], Skini = skines["Χίος"] },
        new Child { FirstName = "Νικόλας", LastName = "Λαζαρίδης", Sex = Sex.Male, Age = 9, ChildType = ChildType.Kataskinotis, Parent = parents["100000044"], Skini = skines["Ψαρά"] },
        new Child { FirstName = "Στέφανος", LastName = "Χαλκιάς", Sex = Sex.Male, Age = 10, ChildType = ChildType.Kataskinotis, Parent = parents["100000045"], Skini = skines["Ψαρά"] },
        new Child { FirstName = "Φίλιππος", LastName = "Βαρβέρης", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000046"], Skini = skines["Άμφισσα"] },
        new Child { FirstName = "Οδυσσέας", LastName = "Σαρρής", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000047"], Skini = skines["Άμφισσα"] },
        new Child { FirstName = "Ευτυχία", LastName = "Σαρρή", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000047"], Skini = skines["Αθήνα"] },
        new Child { FirstName = "Λυδία", LastName = "Πατσή", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000048"], Skini = skines["Αθήνα"] },
        new Child { FirstName = "Ορέστης", LastName = "Κυπραίος", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000049"], Skini = skines["Θήβα"] },
        new Child { FirstName = "Λουκάς", LastName = "Αναγνώστου", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000050"], Skini = skines["Θήβα"] },
        new Child { FirstName = "Μάριος", LastName = "Ραφαηλίδης", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000051"], Skini = skines["Μεσολόγγι"] },
        new Child { FirstName = "Ηλίας", LastName = "Σαββίδης", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000052"], Skini = skines["Μεσολόγγι"] },
        new Child { FirstName = "Αλεξάνδρα", LastName = "Σαββίδου", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000052"], Skini = skines["Αιδηψός"] },
        new Child { FirstName = "Ραλλού", LastName = "Τσακίρη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000053"], Skini = skines["Αιδηψός"] },
        new Child { FirstName = "Αντώνης", LastName = "Μαυρίδης", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000054"], Skini = skines["Ιστιαία"] },
        new Child { FirstName = "Θοδωρής", LastName = "Ζαφειρίου", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000055"], Skini = skines["Ιστιαία"] },
        new Child { FirstName = "Γιώργος", LastName = "Κουτσούκος", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000056"], Skini = skines["Κύμη"] },
        new Child { FirstName = "Μιχάλης", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000057"], Skini = skines["Κύμη"] },
        new Child { FirstName = "Θάλεια", LastName = "Ανδρεάδου", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000057"], Skini = skines["Κάρυστος"] },
        new Child { FirstName = "Κατερίνα", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000058"], Skini = skines["Κάρυστος"] },
        new Child { FirstName = "Ναταλία", LastName = "Λιάπη", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000059"], Skini = skines["Χαλκίδα"] },
        new Child { FirstName = "Ευαγγελία", LastName = "Ρήγα", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000060"], Skini = skines["Χαλκίδα"] },
        new Child { FirstName = "Ροδάνθη", LastName = "Φραγκιαδάκη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000061"], Skini = skines["Ερέτρια"] },
        new Child { FirstName = "Πολυξένη", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000062"], Skini = skines["Ερέτρια"] },
        new Child { FirstName = "Παύλος", LastName = "Τζαννετάκης", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000062"], Skini = skines["Ψαχνά"] },
        new Child { FirstName = "Ραφαήλ", LastName = "Μπακάλης", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000063"], Skini = skines["Ψαχνά"] },
        new Child { FirstName = "Ζωή", LastName = "Σιδηροπούλου", Sex = Sex.Female, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000064"], Skini = skines["Ιωάννινα"] },
        new Child { FirstName = "Αρετή", LastName = "Χατζηγεωργίου", Sex = Sex.Female, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000065"], Skini = skines["Ιωάννινα"] },
        new Child { FirstName = "Τάσος", LastName = "Βλάχος", Sex = Sex.Male, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000066"], Skini = skines["Άρτα"] },
        new Child { FirstName = "Χάρης", LastName = "Κεχαγιάς", Sex = Sex.Male, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000067"], Skini = skines["Άρτα"] },
        new Child { FirstName = "Σταυρούλα", LastName = "Κεχαγιά", Sex = Sex.Female, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000067"], Skini = skines["Ζάλογγο"] },
        new Child { FirstName = "Καλλιόπη", LastName = "Ντόκου", Sex = Sex.Female, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000068"], Skini = skines["Ζάλογγο"] },
        new Child { FirstName = "Λάμπρος", LastName = "Γαλάνης", Sex = Sex.Male, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000069"], Skini = skines["Σούλι"] },
        new Child { FirstName = "Δανιήλ", LastName = "Πανταζής", Sex = Sex.Male, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000070"], Skini = skines["Σούλι"] },
        new Child { FirstName = "Χαρά", LastName = "Θεοχάρη", Sex = Sex.Female, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000071"], Skini = skines["Πίνδος"] },
        new Child { FirstName = "Ηλέκτρα", LastName = "Καλογεράκη", Sex = Sex.Female, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000072"], Skini = skines["Πίνδος"] },
        new Child { FirstName = "Αχιλλέας", LastName = "Καλογεράκης", Sex = Sex.Male, Age = 17, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000072"], Skini = skines["Κορυτσά"] },
        new Child { FirstName = "Ιάσονας", LastName = "Αργυρίου", Sex = Sex.Male, Age = 18, ChildType = ChildType.Ekpaideuomenos, Parent = parents["100000073"], Skini = skines["Κορυτσά"] },
        new Child { FirstName = "Μελίνα", LastName = "Μουστάκα", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000074"], Skini = skines["Λάρισα"] },
        new Child { FirstName = "Νεφέλη", LastName = "Ζερβού", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000075"], Skini = skines["Λάρισα"] },
        new Child { FirstName = "Περικλής", LastName = "Κοντός", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000076"], Skini = skines["Βόλος"] },
        new Child { FirstName = "Σωτήρης", LastName = "Ψαρράς", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000077"], Skini = skines["Βόλος"] },
        new Child { FirstName = "Ελένη", LastName = "Ψαρρά", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000077"], Skini = skines["Τρίκαλα"] },
        new Child { FirstName = "Μαρίνα", LastName = "Λυκούδη", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000078"], Skini = skines["Τρίκαλα"] },
        new Child { FirstName = "Άρης", LastName = "Τσολάκης", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000079"], Skini = skines["Λαμία"] },
        new Child { FirstName = "Νικόλας", LastName = "Σκουλάς", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000080"], Skini = skines["Λαμία"] },
        new Child { FirstName = "Φωτεινή", LastName = "Δρόσου", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000081"], Skini = skines["Νάξος"] },
        new Child { FirstName = "Ιφιγένεια", LastName = "Μελά", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000082"], Skini = skines["Νάξος"] },
        new Child { FirstName = "Στέφανος", LastName = "Μελάς", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000082"], Skini = skines["Πάρος"] },
        new Child { FirstName = "Φίλιππος", LastName = "Νταλάκας", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000083"], Skini = skines["Πάρος"] },
        new Child { FirstName = "Δέσποινα", LastName = "Φιλίππου", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000084"], Skini = skines["Θήρα"] },
        new Child { FirstName = "Ευτυχία", LastName = "Ευθυμίου", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000085"], Skini = skines["Θήρα"] },
        new Child { FirstName = "Οδυσσέας", LastName = "Χριστάκης", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000086"], Skini = skines["Ίος"] },
        new Child { FirstName = "Ορέστης", LastName = "Μανωλάκης", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000087"], Skini = skines["Ίος"] },
        new Child { FirstName = "Λυδία", LastName = "Μανωλάκη", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000087"], Skini = skines["Σύρος"] },
        new Child { FirstName = "Αλεξάνδρα", LastName = "Ρούσσου", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000088"], Skini = skines["Σύρος"] },
        new Child { FirstName = "Λουκάς", LastName = "Σπανός", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000089"], Skini = skines["Τήνος"] },
        new Child { FirstName = "Μάριος", LastName = "Κατσαρός", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000090"], Skini = skines["Τήνος"] },
        new Child { FirstName = "Ραλλού", LastName = "Μπαλτά", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000091"], Skini = skines["Λευκωσία"] },
        new Child { FirstName = "Θάλεια", LastName = "Γκίκα", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000092"], Skini = skines["Λευκωσία"] },
        new Child { FirstName = "Ηλίας", LastName = "Γκίκας", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000092"], Skini = skines["Λεμεσός"] },
        new Child { FirstName = "Αντώνης", LastName = "Τσιρίγος", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000093"], Skini = skines["Λεμεσός"] },
        new Child { FirstName = "Κατερίνα", LastName = "Λαζαρίδου", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000094"], Skini = skines["Παραλίμνι"] },
        new Child { FirstName = "Ναταλία", LastName = "Χαλκιά", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000095"], Skini = skines["Παραλίμνι"] },
        new Child { FirstName = "Ευαγγελία", LastName = "Βαρβέρη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000096"], Skini = skines["Πενταδάκτυλος"] },
        new Child { FirstName = "Ροδάνθη", LastName = "Σαρρή", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000097"], Skini = skines["Πενταδάκτυλος"] },
        new Child { FirstName = "Πολυξένη", LastName = "Σαρρή", Sex = Sex.Female, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000097"], Skini = skines["Λάρνακα"] },
        new Child { FirstName = "Ζωή", LastName = "Πατσή", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000098"], Skini = skines["Λάρνακα"] },
        new Child { FirstName = "Θοδωρής", LastName = "Κυπραίος", Sex = Sex.Male, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000099"], Skini = skines["Πάφος"] },
        new Child { FirstName = "Γιώργος", LastName = "Αναγνώστου", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000100"], Skini = skines["Πάφος"] },
        new Child { FirstName = "Αρετή", LastName = "Ραφαηλίδη", Sex = Sex.Female, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000101"], Skini = skines["Αμμόχωστος"] },
        new Child { FirstName = "Σταυρούλα", LastName = "Σαββίδου", Sex = Sex.Female, Age = 15, ChildType = ChildType.Kataskinotis, Parent = parents["100000102"], Skini = skines["Αμμόχωστος"] },
        new Child { FirstName = "Μιχάλης", LastName = "Σαββίδης", Sex = Sex.Male, Age = 16, ChildType = ChildType.Kataskinotis, Parent = parents["100000102"], Skini = skines["Κερύνεια"] },
        new Child { FirstName = "Παύλος", LastName = "Τσακίρης", Sex = Sex.Male, Age = 14, ChildType = ChildType.Kataskinotis, Parent = parents["100000103"], Skini = skines["Κερύνεια"] },
        new Child { FirstName = "Καλλιόπη", LastName = "Μαυρίδου", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000104"], Skini = skines["Μυκήνες"] },
        new Child { FirstName = "Χαρά", LastName = "Ζαφειρίου", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000105"], Skini = skines["Μυκήνες"] },
        new Child { FirstName = "Ραφαήλ", LastName = "Κουτσούκος", Sex = Sex.Male, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000106"], Skini = skines["Ναύπλιο"] },
        new Child { FirstName = "Τάσος", LastName = "Ανδρεάδης", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000107"], Skini = skines["Ναύπλιο"] },
        new Child { FirstName = "Ηλέκτρα", LastName = "Ανδρεάδου", Sex = Sex.Female, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000107"], Skini = skines["Τρίπολη"] },
        new Child { FirstName = "Μελίνα", LastName = "Πολυχρόνη", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000108"], Skini = skines["Τρίπολη"] },
        new Child { FirstName = "Χάρης", LastName = "Λιάπης", Sex = Sex.Male, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000109"], Skini = skines["Σπάρτη"] },
        new Child { FirstName = "Λάμπρος", LastName = "Ρήγας", Sex = Sex.Male, Age = 13, ChildType = ChildType.Kataskinotis, Parent = parents["100000110"], Skini = skines["Σπάρτη"] },
        new Child { FirstName = "Νεφέλη", LastName = "Φραγκιαδάκη", Sex = Sex.Female, Age = 11, ChildType = ChildType.Kataskinotis, Parent = parents["100000111"], Skini = skines["Πάτρα"] },
        new Child { FirstName = "Ελένη", LastName = "Τζαννετάκη", Sex = Sex.Female, Age = 12, ChildType = ChildType.Kataskinotis, Parent = parents["100000112"], Skini = skines["Πάτρα"] },
    ];
}
