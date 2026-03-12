namespace Methods_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Asks for whole numbers and stores them as x and y repectivles
            Console.WriteLine("Please Enter a whole number");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Another Whole Number angry face emoji!!!!");
            int y = Convert.ToInt32(Console.ReadLine());
            //asks user for name
            Console.WriteLine(Multiply(x,y));
            Console.WriteLine("What is your name my sigma?");
            string name = Console.ReadLine();

            WelcomeUser(name); // Uses WelcomeUser method

            Goodbye(); // Uses Goodbye method
        }

        static int Multiply(int num1, int num2) // multiplies num1 and num2
        {
            return num1 * num2; 
        }

        static void WelcomeUser(string username) // Greets user
        {
            Console.WriteLine($"Hello, {username}! #Skibiti Toilet Friend!");
        }

        static void Goodbye() // Tells user goodbye
        {
            Console.WriteLine("Goodbye My Skbiti Sigma");
        }

    }
}
