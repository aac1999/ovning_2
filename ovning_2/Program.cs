namespace ovning_2;

using System;

class Program
{
    static void Main(string[] args)
    {
        // Håller programmet igång
        bool isRunning = true;

        // Visar menyn 
        while (isRunning)
        {
            Console.WriteLine("\n=== HUVUDMENY ===");
            Console.WriteLine("Välj en funktion genom att skriva en siffra:");
            Console.WriteLine("0. Avsluta programmet");
            Console.WriteLine("1. Ungdom eller pensionär");
            Console.WriteLine("2. Beräkna pris för ett helt sällskap");
            Console.WriteLine("3. Upprepa text tio gånger");
            Console.WriteLine("4. Hitta det tredje ordet i en mening");
            Console.Write("Ditt val: ");

            string choice = Console.ReadLine();

            // Hanterar menyval
            switch (choice)
            {
                case "0":
                    isRunning = false;
                    Console.WriteLine("Programmet avslutas. Hej då!");
                    break;

                case "1":
                    Console.Write("Ange din ålder: ");
                    int age = int.Parse(Console.ReadLine());

                    // Kontrollerar vilket biljettpris som gäller
                    if (age < 20)
                    {
                        Console.WriteLine("Ungdomspris: 80kr");
                    }
                    else
                    {
                        if (age > 64)
                        {
                            Console.WriteLine("Pensionärspris: 90kr");
                        }
                        else
                        {
                            Console.WriteLine("Standardpris: 120kr");
                        }
                    }
                    break;

                case "2":
                    Console.Write("Hur många personer är ni? ");
                    int numberOfPeople = int.Parse(Console.ReadLine());

                    int totalCost = 0;

                    // Frågar efter ålder för varje person
                    for (int i = 1; i <= numberOfPeople; i++)
                    {
                        Console.Write("Ange ålder för person " + i + ": ");
                        int personAge = int.Parse(Console.ReadLine());

                        // Lägger till rätt biljettpris
                        if (personAge < 20)
                        {
                            totalCost += 80;
                        }
                        else if (personAge > 64)
                        {
                            totalCost += 90;
                        }
                        else
                        {
                            totalCost += 120;
                        }
                    }

                    // Visar sammanfattningen
                    Console.WriteLine("\n=== SAMMANFATTNING ===");
                    Console.WriteLine("Antal personer: " + numberOfPeople);
                    Console.WriteLine("Totalkostnad: " + totalCost + " kr");
                    break;

                case "3":
                    Console.Write("Skriv en text: ");
                    string input = Console.ReadLine();

                    // Skriver ut texten 10 gånger
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.Write(i + ". " + input + " ");
                    }

                    Console.WriteLine();
                    break;

                case "4":
                    Console.Write("Skriv en mening med minst tre ord: ");
                    string sentence = Console.ReadLine();

                    // Delar upp meningen vid mellanslag
                    var words = sentence.Split(' ');

                    // Hämtar det tredje ordet
                    if (words.Length >= 3)
                    {
                        Console.WriteLine("Det tredje ordet är: " + words[2]);
                    }
                    else
                    {
                        Console.WriteLine("Du måste skriva minst tre ord!");
                    }
                    break;

                default:
                    Console.WriteLine("Felaktigt val! Försök igen.");
                    break;
            }
        }
    }
}