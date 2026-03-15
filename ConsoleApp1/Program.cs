using System;
using System.Collections.Generic;
using System.Linq;
using core;   // fontos: a core projekt namespace-e

namespace console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Adatok beolvasása
            List<Operett> lista = Services.GetAll();

            // 1. feladat – hány mű szerepel az adatbázisban?
            int muvekSzama = lista
                .Select(x => x.Muid)
                .Distinct()
                .Count();

            Console.WriteLine($"1. Művek száma az adatbázisban: {muvekSzama}");

            // 2. feladat – hány operett az 1920-as években?
            int ev1920 = lista
                .Where(x => x.Ev >= 1920 && x.Ev <= 1929)
                .Select(x => x.Muid)
                .Distinct()
                .Count();

            Console.WriteLine($"2. Az 1920-as években bemutatott operettek száma: {ev1920}");

            // 3. feladat – kérjen be egy címet, írja ki az adatokat és alkotókat
            Console.Write("\n3. Adjon meg egy operett címet: ");
            string cim = Console.ReadLine();

            var talalat = lista
                .Where(x => x.Cim.Equals(cim, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (talalat.Count == 0)
            {
                Console.WriteLine("Nincs ilyen című operett az adatbázisban.");
            }
            else
            {
                var elso = talalat.First();
                Console.WriteLine($"\n{elso.Cim} ({elso.Ev})");
                Console.WriteLine($"{elso.Szinhaz}, {elso.Felvonas} felvonás\n");
                Console.WriteLine("Alkotók:");

                foreach (var a in talalat)
                {
                    Console.WriteLine($" - {a.Nev} ({a.Tipus})");
                }
            }

            // 4. feladat – Services metódus: több mint 3 felvonásos-e?
            // (A metódust a Services.cs-hez kell hozzáadni, de a meglévő kódot nem módosítja.)
            // public static bool TobbMintHaromFelvonasos(Operett o) => o.Felvonas > 3;

            // 5. feladat – hány operett több mint 3 felvonásos?
            int dbTobbMint3 = lista
                .Where(x => Services.TobbMintHaromFelvonasos(x))
                .Select(x => x.Muid)
                .Distinct()
                .Count();

            Console.WriteLine($"\n5. 3-nál több felvonásos operettek száma: {dbTobbMint3}");

            Console.WriteLine("\nNyomjon Entert a kilépéshez...");
            Console.ReadLine();
        }
    }
}
