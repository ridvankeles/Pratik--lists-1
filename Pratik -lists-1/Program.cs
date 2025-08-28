using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Davetliler listesi
        List<string> davetliler = new List<string>()
        {
            "Bülent Ersoy",
            "Ajda Pekkan",
            "Ebru Gündeş",
            "Hadise",
            "Hande Yener",
            "Tarkan",
            "Funda Arar",
            "Demet Akalın"
        };

        Console.WriteLine("--- For Döngüsü ile Davetliler ---");
        for (int i = 0; i < davetliler.Count; i++)
        {
            Console.WriteLine(davetliler[i]);
        }

        Console.WriteLine("\n--- Foreach Döngüsü ile Davetliler ---");
        foreach (string isim in davetliler)
        {
            Console.WriteLine(isim);
        }
    }
}