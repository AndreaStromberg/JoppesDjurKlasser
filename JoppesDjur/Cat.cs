using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoppesDjur
{
    internal class Cat : Animal
    {
        //konstruktor
        public Cat(int age, string name) : base(age, name)

        {
            FavouriteFood = "sill";
            Hungry = false;
        }

        /*TODO:?? Skapa en konstruktorn som har värden Age och String om argument*/

        //overridemetod på metoden interact i basklassen
        public override void Interact()
        {
            Console.WriteLine("Katten spinner");

            //Om katten leker blir den hungrig
            Hungry = true;
        }

        //overridemetod på metoden eat i basklassen
        public override void Eat(string food)
        {
            if (food == FavouriteFood)
            {
                Console.WriteLine("Kissen tuggar glatt i sig {0}", FavouriteFood);
            }
            else
            {
                Console.WriteLine("Katten jagar efter en mus");

            }
        }
    }
}
