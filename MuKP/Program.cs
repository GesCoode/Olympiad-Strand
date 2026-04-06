using System;
using System.Collections.Generic;

internal class Program
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        var guests = new List<(int Arrive, int Klasse, int PrepareTime, string Name, int Index)>(n);

        for (int i = 0; i < n; i++)
        {
            string[] input = Console.ReadLine().Split(' ');
            string naam = "";
            for (int j = 3; j < input.Length; j++) naam += input[j] + " ";
            guests.Add((
                int.Parse(input[0]),
                int.Parse(input[1]),
                int.Parse(input[2]),
                naam,
                i
            ));
        }

        guests.Sort((a, b) => a.Arrive.CompareTo(b.Arrive));

        var queue = new SortedSet<(int Klasse, int Arrive, int PrepareTime, string Name, int Index)>(
            Comparer<(int Klasse, int Arrive, int PrepareTime, string Name, int Index)>.Create((a, b) =>
            {
                if (a.Klasse != b.Klasse) return a.Klasse.CompareTo(b.Klasse);
                if (a.Arrive != b.Arrive) return a.Arrive.CompareTo(b.Arrive);
                return a.Index.CompareTo(b.Index);
            })
        );

        int currentTime = 0;
        int guestIndex = 0;
        int processedGuests = 0;

        while (processedGuests < n)
        {
            if (queue.Count == 0 && guestIndex < n)
                currentTime = Math.Max(currentTime, guests[guestIndex].Arrive);

            while (guestIndex < n && guests[guestIndex].Arrive <= currentTime)
            {
                queue.Add((guests[guestIndex].Klasse, guests[guestIndex].Arrive, guests[guestIndex].PrepareTime,
                    guests[guestIndex].Name, guests[guestIndex].Index));
                guestIndex++;
            }

            if (queue.Count > 0)
            {
                var servingGuest = queue.Min;
                queue.Remove(servingGuest);
                currentTime += servingGuest.PrepareTime;
                Console.WriteLine(servingGuest.Name);
                processedGuests++;
            }
        }
    }
}