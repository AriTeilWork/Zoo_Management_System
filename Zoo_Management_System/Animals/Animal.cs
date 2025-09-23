using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_Management_System.Animals
{
    public abstract class Animal
    {
        private string name;
        private int age;


        public string Name
        {
            get => name;
            set => name = value;
        }


        public int Age
        {
            get => age;
            set
            {
                if (value >= 0)
                    age = value;
                else
                    throw new ArgumentException("Not Null");
            }
        }


        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }


        public abstract string MakeSound();
    }
}
