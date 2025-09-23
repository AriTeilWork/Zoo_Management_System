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
            List<Animal> zoo = new List<Animal>();
            zoo.Add(new Lion("Simba", 5, true));
            zoo.Add(new Parrot("Polly", 2));
            zoo.Add(new Snake("Nagini", 4, true));

            foreach (var animal in zoo)
            {
                Console.WriteLine($"{animal.Name} says: {animal.MakeSound()}");
            }
        }
    }
}
