namespace VereistenAnalyseOefening
{
    internal class Program
    {
        public static void InlogControle()
        {
            string username;
            string password;
            string correctUsername = "SaadPXL2025-2026";
            string correctPassword = "2105-PXL";
            int counter = 0;

            while (counter < 3)
            {
                Console.Write("Username: ");
                username = Console.ReadLine();

                Console.Write("Password: ");
                password = Console.ReadLine();


                if (username.Equals(correctUsername) && password.Equals(correctPassword))
                {
                    Console.WriteLine("//------------------------//");
                    Console.WriteLine($"Welkom {username}!");
                    Console.WriteLine("//------------------------//");
                    return;
                }
                counter++;

                if (counter < 3)
                {
                    Console.WriteLine("Foute invoer!");
                }
                else if (counter == 3)
                {
                    Console.WriteLine("BLOCKED! Meer dan 3 verkeerde pogingen!");
                    return;
                }
            }
        }
        static void Main(string[] args)

        {

            InlogControle();

        
        }
    }
}
