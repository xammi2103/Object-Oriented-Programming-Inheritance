using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance___11._04._25
{
    internal class Animal
    {
        string name;
        int x;
        int y;
        string color;

        protected string Name { get; set; }
        protected string Color { get; set; }

        public int X { get; set; }
        public int Y { get; set; }

        public Animal(string name, string color, int x, int y)
        {
            Name = name;
            Color= color;
            X = x;
            Y = y;
        }

        public void ShowLocation()
        {
            Console.WriteLine($"Animal {name} is located on coordinates: ({X},{Y})");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Sound...");
        }
    }
}
