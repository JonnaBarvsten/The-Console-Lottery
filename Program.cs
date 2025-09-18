using System;

namespace The_Console_Lottery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] userTickets = new int[5];
            Console.WriteLine("Welcome to the lottery!");
            Console.WriteLine("You can buy up to 5 tickets!");

           
            int position = 0;

        while(position < 5)
            {
                getUserNumber(ref position, userTickets);

                Console.WriteLine("Do you want to buy a new ticket? Y/N? ");
                string buyTicket = Console.ReadLine().ToUpper();

                if(buyTicket == "N") 
                {
                    break;
                }
            }

            // Console.write(Your numbers)
            Console.Clear();
            
      

           int[] winningTickets = GetWinningNumbers();
           // Console.WriteLine(winningTickets);
            var checkForWin = winningTickets.Intersect(userTickets);

            if (checkForWin.Any())
            {
                Thread.Sleep(1000);

                Console.WriteLine("The winning numbers are: ");
                foreach(var n in winningTickets)
                {
                    Thread.Sleep(800);
                    Console.WriteLine(n + " ");
                }
                Thread.Sleep(1000);

                Console.WriteLine("\nYou have: ");
                foreach (var n in userTickets)
                {
                    Thread.Sleep(200);
                    Console.WriteLine(n + " ");
                }
                Thread.Sleep(800);
                Console.WriteLine("\nCongratulation, you won nothing!");

            }
            else
            {
                Thread.Sleep(1000);

                Console.WriteLine("The winning numbers are: ");
                foreach (var n in winningTickets)
                {
                    Thread.Sleep(800);
                    Console.WriteLine(n + " ");
                }
                Thread.Sleep(1000);

                Console.WriteLine("\nYou have: ");
                foreach (var n in userTickets)
                {
                    Thread.Sleep(200);
                    Console.WriteLine(n + " ");
                }
                Thread.Sleep(800);
                Console.WriteLine("\nYour ticket doesn't match. Loooser!!");
            }
           

        }

        public static int getUserNumber(ref int position, int[] userTickets)
        {
            
            Console.WriteLine("To buy a ticket write a number between 1-50");
            string userInput = Console.ReadLine();
            int ticketValue = int.Parse(userInput);
            if(ticketValue > 0 && ticketValue < 51 )
            {
            userTickets[position] = ticketValue;
            }
            else
            {
                Console.WriteLine("Please enter a number between 1-50");
                getUserNumber(ref position, userTickets);
            }

            position++;
            return ticketValue;

        }

        public static int[] GetWinningNumbers() 
        {
            int[] winningNumbers = new int [3];


            for (int i = 0; i < 3; i++)
            {
                Random rnd = new Random();
                int winningNumber = rnd.Next(1, 51);

                winningNumbers[i] = winningNumber;

            }

            return winningNumbers;


        }
    }
}
