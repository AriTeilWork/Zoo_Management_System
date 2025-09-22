using System;
using System.Linq;
using System.Collections.Generic;
using Zoo_Management_System.Animals;
using Zoo_Management_System.Interfaces;

namespace Zoo_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Animal> zoo = new List<Animal>
            {
                new Lion("Simba", 5, true),
                new Parrot("Polly", 2),
                new Snake("Kaa", 4, true)
            };

            foreach (var animal in zoo)
            {
                animal.MakeSound();
            }

            Console.WriteLine("--- Feeding Animals ---");
            foreach (var animal in zoo.OfType<IFeedable>())
            {
                animal.Feed();
            }

            var parrot = zoo[1] as Parrot;
            parrot?.LearnWord("Hello");
            parrot?.LearnWord("Bye");
            parrot?.MakeSound();
        }
    }
}
