using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance___11._04._25
{
    internal class Dog : Animal
    {
        public int Annoyance { get; set; }

        public Dog(string name, string color, int x, int y, int annoyance):base(name, color, x, y)
        {
            Annoyance = annoyance;
        }

        public override void MakeSound()
        {
            for (int i = 0; i < Annoyance; i++)
            {
                Console.WriteLine("BARK!");
            }
        }
    }
}
