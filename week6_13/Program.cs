namespace week6_13
{

    public enum Drinks
    {
        Cola, Fanta, Beer, Vodka, thea, Coffee
    }
    class Program
    {
        Dictionary<(int, string), (DayOfWeek, TimeOnly)> times = new Dictionary<(int, string), (DayOfWeek, TimeOnly)>();
        

        public Program()
        {
            TimeOnly morning = new TimeOnly(9, 0);
            TimeOnly midday = new TimeOnly(12, 0);
            TimeOnly afternoon = new TimeOnly(16, 0);
            TimeOnly evening= new TimeOnly(19, 0);
            times.Add((0, "Start the day with a nice cup of coffee"), (DayOfWeek.Monday, morning));
            times.Add((1, "Maybe time for a refill or two?"), (DayOfWeek.Monday, midday));
            times.Add((2, "At this point might as well eat the whole bag of danm coffee beans, danm ass bean motherfucka"), afternoon));
            times.Add((1, "coffee  skonjaqckom blyad"), (DayOfWeek.Monday, evening));

        }

        static string GetUserInputToLower()
        {
            string? user_input = Console.ReadLine();
            if (user_input == null)
            {
                return user_input = "GetUserInput() user_input:null";
            }
            else
            {
                return user_input = user_input.ToLower();
            }
        }

        void Runprogram()
        {
            bool isplaying = false;
            string user_input;
            Console.WriteLine("Would to check the time? yes or no?: ");
            user_input = GetUserInputToLower();

            if (user_input == "yes") { isplaying = true; }
            while (isplaying)
            {
                
            }
            return;
        }

        void CheckCurrenttime()
        {
            
        }

        static void Main(string[] args)
        {

        }
    }
}

/* 
 In dit programma kies je je favoriete fruitsap en reageert het systeem met specifieke berichten die zijn gebaseerd op de tijd. Gebruik een enum voor de keuzes.

Om het het huidige uur te vinden kun je DateTime.Now.Hour gebruiken, deze kan ook in je if

Voor elk sap worden de volgende beslissingen genomen:

Appelsap:
Het programma controleert of het voor of na de middag is:
Voor de middag (0:00 - 11:59): Het programma toont het bericht: "Geniet van je Appelsap bij het ontbijt!"
Na de middag (12:00 en later): Het programma geeft het bericht weer: "Appelsap is heerlijk op elk moment van de dag."
Sinaasappelsap:
Het programma beoordeelt ook hier de tijdstip:
Voor de middag: Het toont het bericht: "Sinaasappelsap is perfect bij je ochtendmaaltijd!"
Na de middag: Het bericht wordt: "Een verfrissend glas Sinaasappelsap in de middag."
Druivensap:
Tijdstip is ook hierbij bepalend:
Voor de avond (vóór 18:00): Het biedt het bericht: "Druivensap is een voedzame keuze voor de rest van de dag!"
In de avond (18:00 en verder): Het programma geeft weer: "Een ideaal drankje voor de avondviering."
*/