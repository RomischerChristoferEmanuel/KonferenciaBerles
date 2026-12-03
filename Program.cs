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
int kave = adatok.Count(x=>x.KaveSzunet==true);
Console.WriteLine($"Kávészünetes bérlések száma: {kave} db");

Console.WriteLine("\nNAGYTEREM bérlések");
var ber = adatok.Where(x => x.TeremTipus == "NAGYTEREM");
foreach(Teremberles uj in ber)
{
    Console.WriteLine($"{uj.CegNev} ({uj.ResztevokSzama} fő)");
}

Console.WriteLine($"Volt 300 000 Ft feletti bérlés: {(adatok.Any(x=>x.FizetendoOsszeg()>300000) ? "Igen" : "Nem")}");
Console.WriteLine("\nTop 3 legnagyobb létszámú rendezvény:");
var toph = adatok.OrderByDescending(x => x.FizetendoOsszeg()).Take(3);
int c = 1;
foreach(Teremberles top in toph)
{
    Console.WriteLine($"{c}. {top.CegNev} - {top.ResztevokSzama} fő");
    c++;
}