using AutoszervizKezelo;

var munkalapok = File.ReadAllLines("munkalapok.txt").Select(s => new munkalap(s)).ToList();

Console.WriteLine("Rögzített munkalapok:");
munkalapok.ForEach(Console.WriteLine);

Console.WriteLine("\nAlapvető statisztikák:");
Console.WriteLine($"Szerviz teljes bevétele: {munkalapok.Sum(x => x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb javítás: {munkalapok.Min(x => x.Munkaora)} leghosszabb javítás: {munkalapok.Max(x => x.Munkaora)} óra");
Console.WriteLine($"Átlagos munkaidő: {munkalapok.Average(x => x.Munkaora):F1} óra");
var legtobb = munkalapok.MaxBy(x => x.FizetendoOsszeg())!;
Console.WriteLine($"Legtöbbet fizető ügyfél: {legtobb.ugyfelNev} ({legtobb.FizetendoOsszeg()} Ft)");
Console.WriteLine($"Fizetős munkalapok száma: {munkalapok.Count(x => !x.garancialis)} db");

Console.WriteLine("\nDöntések:");
Console.WriteLine($"Volt 150 000 Ft feletti javítás: {(munkalapok.Any(x => x.FizetendoOsszeg() > 150000) ? "Igen" : "Nem")}");
Console.WriteLine($"Minden munkalapon legalább 10 000 Ft az alkatrészár: {(munkalapok.All(x => x.Alkatreszar >= 10000) ? "Igen" : "Nem")}");