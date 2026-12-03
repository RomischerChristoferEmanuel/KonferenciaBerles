using KonferenciaBerles;
List<Teremberles> adatok = new List<Teremberles>();
foreach(string sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    adatok.Add(new Teremberles(sor));
}
foreach(Teremberles akt in adatok)
{
    Console.WriteLine(akt);
}