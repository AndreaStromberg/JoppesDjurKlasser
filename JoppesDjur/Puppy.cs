using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoppesDjur
{
    //klass som ärver från klassen Dog
    internal class Puppy : Dog
    {
        //Medlemsvariabel specifik för Puppy-klassen
        private int Months {  get; set; }

        
        //TODO: kolla att det funkar att skicka 0 till baskonstruktorn på det där sättet 
        //Konstruktor där age och name skickas till baskonstruktorn. Age sätts till 0. Tar även month som inparameter
        public Puppy(int age, string name, int months) : base(0, name)
        {
            Months = months;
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
            return string.Format("Valpen heter {0}, är {1} månader gammal och är {2}. Favoritmaten är {3}", Name, Months, hungrig, FavouriteFood);
        }
    }
}
