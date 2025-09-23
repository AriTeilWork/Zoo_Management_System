using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zoo_Management_System.Interfaces;

namespace Zoo_Management_System.Animals
{
    public class Lion: Animal, IFeedable
    {
        public bool IsAlpha { get; set; }


        public Lion(string name, int age, bool isAlpha) : base(name, age)
        {
            IsAlpha = isAlpha;
        }


        public override string MakeSound() => "Roar";


        public void Feed()
        {
            Console.WriteLine($"{Name} eat meat.");
        }
    }
}
