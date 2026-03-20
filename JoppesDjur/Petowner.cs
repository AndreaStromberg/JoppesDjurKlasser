using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoppesDjur
{
    internal class Petowner
    {
        private string Name {  get; set; }
        private Animal[] djur { get; set; } //Vektor för djur man som djurägaren äger

         

        //konstruktor
        public Petowner()
        {
            //skapar vektor med 3 platser
            djur = new Animal[3];

            //skapar tre nya djurobjekt som lagras i vektorn
            djur[0] = new Cat(5, "Norris");
            djur[1] = new Dog(8, "Mersu");
            djur[2] = new Puppy(0, "Fjodor", 3);
        }
        public void Run()
        {
            //MENY FÖR ATT VÄLJA VAD MAN VILL GÖRA

            int nr = 0; //variabel för att hålla reda på vilket val användaren gör

            //whileloop som körs så länge användaren inte väljer att avsluta programmet
            while (nr != 4)
            {
                Console.WriteLine("\nVad vill du göra?");
                Console.WriteLine("1) Skriva ut alla djur");
                Console.WriteLine("2) Mata ett djur");
                Console.WriteLine("3) Leka med ett djur");
                Console.WriteLine("4) Avsluta programmet");
                Console.WriteLine("Ange siffra 1-4 för det du vill göra");

                string str = Console.ReadLine();

                //Try-catch-konstruktionen hanterar eventuella felinmatningar från användaren.
                bool okonverterad = true; //variabel som håller reda på om str konverterats till int-variabel
                while(okonverterad)
                {
                    try
                    {
                        nr = Convert.ToInt32(str);

                        //kollar att det inmatade talet är 1-4
                        if(nr < 1 || nr > 4)
                        {
                            Console.WriteLine("Ange siffra 1-4");
                            str = Console.ReadLine();
                        }
                        //om det lyckas att konvertera str till en int-variabel och siffran är 1-4 bryts while-loopen genom att
                        //okonverterad ändras till false
                        else
                        {
                            okonverterad = false;
                        }

                            
                    }

                    catch
                    {
                        Console.WriteLine("Ange bara en siffra");
                        str = Console.ReadLine();
                    }
                }
                

                Console.WriteLine();

                switch (nr)
                {
                    case 1:
                        PrintAnimals();
                        break;

                    case 2:
                        Feed();
                        break;

                    case 3:
                        Play();
                        break;

                }

            }


        }

        //Metod för att skriva ut alla djur med en loop
        public void PrintAnimals()
		{
			for (int i = 0; i < djur.Length; i++)
            {
                int djurnummer = i + 1; //variabel för vilket djur det handlar om
                Console.WriteLine("djur " + djurnummer + ": " + djur[i]);
            }
		}

        //metod för att mata ett djur
        public void Feed()
        {
            //anropar metoden ValjDjur för att välja vilket djur som ska matas
            int djurnummer = ValjDjur();

            //variabel för att veta om djuret har blivit matat eller inte
            bool harMatat = false; 

            //loop som körs så länge man inte har lyckats mata ett djur
            while(harMatat == false)
            {
                
                    Console.WriteLine("Vad ska djuret få att äta?");
                    string food = Console.ReadLine().ToLower();

                    //anropar metod för djuret man valt
                    djur[djurnummer - 1].Eat(food);

                    harMatat = true;

            }
        }

        //Metod för att välja djur
        public int ValjDjur()
        {
            //variabel för att hålla reda på vilket djur som valts
            int nr = 0; ; 
            //variabel för att hålla reda på om man lyckats välja ett djur
            bool djurValt = false;

            //loop som körs så länge man inte har lyckats välja ett djur
            while(djurValt == false)
            {
                Console.WriteLine("Vilket djur? ");
                PrintAnimals();
                Console.WriteLine("Ange siffran för djuret du vill välja ");

                string str = Console.ReadLine();

                //kolla att användaren har matat in en siffra
                try
                {
                    nr = Convert.ToInt32(str);
                    djurValt = true;
                }

                catch
                {
                    Console.WriteLine("Ange endast en siffra");
                }
            }

            return nr;

        }
        

        public void Play()
        {
            //välja djur att leka med genom att anropa metoden ValjDjur
            int djurnummer = ValjDjur();

            //Leka med djuret genom att anropa metoden för det djuret
            djur[djurnummer - 1].Interact();

        }

    }
}
