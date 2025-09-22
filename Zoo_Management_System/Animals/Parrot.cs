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


        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Parrot): Squawk!");
            if (Vocabulary.Count > 0)
            {
                Console.WriteLine($"Also can say: {string.Join(", ", Vocabulary)}");
            }
        }


        public void Feed()
        {
            Console.WriteLine($"{Name} eat seeds.");
        }
    }
}
