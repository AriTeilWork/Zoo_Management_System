using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zoo_Management_System.Interfaces;

namespace Zoo_Management_System.Animals
{
    public class Parrot : Animal, IFeedable
    {
        public List<string> Vocabulary { get; private set; }


        public Parrot(string name, int age) : base(name, age)
        {
            Vocabulary = new List<string>();
        }


        public void LearnWord(string word)
        {
            Vocabulary.Add(word);
        }


        public override string MakeSound() => "Squawk";


        public void Feed()
        {
            Console.WriteLine($"{Name} eat seeds.");
        }
    }
}
