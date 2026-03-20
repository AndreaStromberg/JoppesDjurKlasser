namespace JoppesDjur
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //skapar en djurägare som heter Jocke
            Petowner Jocke = new Petowner();

            //startar Run-metoden i klassen petowner som styr programmet
            Jocke.Run();
            /*Via metoden Run som tillhör objektet Jocke så styrs hela programmet".
			 * Objektet Jocke skapas av klassen petowner.
			 * Från detta nya objekt körs metoden Run() som hela programmet utgår ifrån.
			 * I denna metod ska en meny visas där man kan genomföra olika aktiviteter
			 * När metoden Run är klar (om man väljer att avsluta menyn) så kommer inget mer att hända */

            // TODO: Implement Functionality Here

            Console.Write("Press any key to continue . . . ");
            Console.ReadKey(true);
        }
    }
}