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

    public static async Task SeedAsync(AppDbContext appDbContext, ILogger logger)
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
}
