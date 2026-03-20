using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoppesDjur
{
    //En abstrakt superklass som övriga djurklasser ärver ifrån. Att den är abstract innebär att det inte går att göra några objekt direkt av denna
    //superklass, bara av subklasserna som ärver av den. 
    public abstract class Animal
    {
        //klassens medlemsvariabeler
        protected int Age { get; set; }
        protected string Name { get; set; }
        protected bool Hungry { get; set; }
        protected string FavouriteFood { get; set; }


        //konstruktor
        protected Animal(int age, string name)
        {
            Age = age;
            Name = name;
            Hungry = false;
            FavouriteFood = "morotsblast";
        }

        //metod för att äta. Metoden är virtual för att det ska gå att göra en override på den i subklasserna
        public virtual void Eat(string food)

        {
            if (FavouriteFood == food)
            {
                //skriver ut att djuret äter och blir mätt
                Console.WriteLine("Djuret äter " + food + " och blir mätt");
                //sätter variabeln hungrig till false
                Hungry = false;
            }
            else
            {
                //skriver ut att djuret inte gillar maten och är hungrig
                Console.WriteLine("Djuret gillar inte " + food + " och är hungrig!!");
                //sätter variaben Hungry till true
                Hungry = true;
            }
        }
        
        public virtual void Interact()
        {
            Console.WriteLine("Djuret viftar glatt på svansen");

            //Om djuret leker så blir det sedan hungrigt
            Hungry = true;
        }

        

        public override string ToString()
        {
            //stringvariabel som visar om djuret är hungrigt eller inte
            string hungrig = "";
            if (Hungry)
            {
                hungrig = "hungrig";
            }
            else
            {
                hungrig = "inte hungrig";
            }
            /*Skapa en lämplig utskrift här för när vi skriver ut ett objekt.*/
            return string.Format("Djuret heter {0}, är {1} år gammal och är {2}. Favoritmaten är {3}", Name, Age, hungrig, FavouriteFood);
        }
    }
}
