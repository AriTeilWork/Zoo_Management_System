using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zoo_Management_System.Interfaces;

namespace Zoo_Management_System.Animals
{
    public class Snake : Animal, IFeedable  
    {
        public bool IsVenomous { get; private set; }


        public Snake(string name, int age, bool isVenomous) : base(name, age)
        {
            IsVenomous = isVenomous;
        }


        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Snake): Hiss!");
        }


        public void Feed()
        {
            Console.WriteLine($"{Name} eat .rodents");
        }
    }
}
