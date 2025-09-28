class Program
{
    static void Main()
    {
        // Hvad der er på lageret
        string[] parts = { "hydraulic pump", "PLC module", "servo motor" };

        // Greetings til kunden
        Console.WriteLine("Hi and welcome to the spare parts inventory!");
        Console.WriteLine("Which part do you need? Write beside the arrow");

        
        
        
        // Loop der kører
        while (true)
        {
            Console.Write("> ");
            string? request = Console.ReadLine();

            
            if (request is null) continue; // kører igen

            
            
            
            // Special spørgsmål som skal staves præcis rigtigt med ? tegn  (must match exactly) så skal den vise de varer der er på lageret 
            if (request == "Do you actually have any parts?"
                || request == "Is there anything in stock at all?")
            {
                Console.WriteLine($"We have {parts.Length} part(s)!");
                foreach (var p in parts)
                {
                    Console.WriteLine(p);
                }
                // loop der kører
                continue;
            }

            
            
            // Her tjekkes for præcise dele/varer på lageret 
            bool found = false;
            foreach (var p in parts)
            {
                if (request == p)
                {
                    Console.WriteLine($"I've got {p} here for you. Bye!");
                    found = true;
                    break;
                }
            }

            
            if (found) break;

            // Hvis de varer eller dele ikke findes på lageret så skal systemet sende denne besked:
            Console.WriteLine($"I am afraid we don't have any {request} in the inventory");
            Console.WriteLine("Which part do you need?");
        }
    }
}