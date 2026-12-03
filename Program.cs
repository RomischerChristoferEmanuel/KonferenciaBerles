using KonferenciaBerles;
List<Teremberles> adatok = new List<Teremberles>();
Console.WriteLine("Rögzített terembérlések:");
foreach(string sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    adatok.Add(new Teremberles(sor));
}
foreach(Teremberles akt in adatok)
{
    Console.WriteLine(akt);
}
Console.WriteLine("\nÖsszesített statisztika:");
int telj = adatok.Sum(x => x.FizetendoOsszeg());
Console.WriteLine($"Konferenciaközpont teljes bevétele: {telj} Ft");
int min = adatok.Min(x => x.BereltOrak);
int max = adatok.Max(x => x.BereltOrak);
Console.WriteLine($"Legrövidebb bérlés: {min} óra, leghosszabb bérlés: {max} óra");
Console.WriteLine($"Átlagos résztvevői létszám: {adatok.Average(x=>x.ResztevokSzama):F1} fő");
Teremberles leg = adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető cég: {leg.CegNev} ({leg.FizetendoOsszeg()} Ft)");