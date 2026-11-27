using System.IO;
using Autókölcsönző_Nyilvántartás;

List<Auto> adatok = new List<Auto>();

if (File.Exists("autok.txt"))
{
    foreach(string sor in File.ReadAllLines("autok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Auto auto = new Auto(sor);
            adatok.Add(auto);
            Console.WriteLine(auto);
        }
    }
}
int omk = adatok.Sum(k => k.FutottKm);
double anbd = adatok.Average(a => a.NapiDij);
int mifk = adatok.Min(mi => mi.FutottKm);
int mbd = adatok.Max(ma => ma.NapiDij);
int tdb = adatok.Count(t => t.KategoriaEgyezik("tEhErAuTó"));
int sdb = adatok.Count(s => s.Kategoria == "SUV");
bool vo = adatok.Any(v => v.NapiDij < 10000);

Console.WriteLine($"Összes megtett kilométer: {omk:N0} km");
Console.WriteLine($"Átlagos napi bérleti díj: {anbd:N0} Ft");
Console.WriteLine($"Legkevesebb futott kilométer: {mifk:N0} ");
Console.WriteLine($" napi bérleti díj: {mbd:N0} ");
Console.WriteLine($" Teherautók száma a flottában: {tdb} ");
Console.WriteLine($" SUV-ok száma a flottában: {sdb} ");
Console.WriteLine($" 10 000 Ft alatti napi díjú autó? {(vo ? "Igen" : "Nem")}");

