namespace Topic_7._1___Assignement__Casino_Game_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random generator = new Random();
            bool endGame = false;
            int randomNumber, score = 3, headsOrTails, round = 1;

            Console.WriteLine("Welcome to... HEADS or TAILS!");

            while (!endGame)
            {
                Console.WriteLine();
                Console.WriteLine("-----------");
                Console.WriteLine("  Round " + round);
                Console.WriteLine("-----------");
                Console.WriteLine();
                Console.WriteLine("Flipping coins...");
                randomNumber = generator.Next(1, 3);
                Console.WriteLine();
                Console.WriteLine("Select 1 for HEADS \t Select 2 for TAILS \t Select 3 for QUIT");
                Console.WriteLine();
                Console.WriteLine("You currently have " + score + " points.");
                Console.WriteLine();
                Console.Write("Selection: ");

                while (!int.TryParse(Console.ReadLine(), out headsOrTails))
                {
                    Console.WriteLine();
                    Console.WriteLine("That is not a valid selection.");
                    Console.WriteLine();
                    Console.Write("Selection: ");
                }

                if (headsOrTails == 3)
                {
                    endGame = true;
                    Console.WriteLine();
                    Console.WriteLine("Thanks for playing! Your final score was: " + score);
                }
                else if (score <=0)
                {
                    endGame = true;
                    Console.WriteLine();
                    Console.WriteLine("GAME OVER");
                }
                else if (headsOrTails > 3)
                {
                    round++;
                    score--;
                    Console.WriteLine();
                    Console.WriteLine("That is not a valid selection. A point has been deducted for failure to read the rules.");
                }
                else if (headsOrTails != randomNumber)
                {
                    round++;
                    score--;

                    if (randomNumber == 1)
                    {
                        drawHeads();
                    }
                    else if (randomNumber == 2)
                    {
                        drawTails();
                    }

                    Console.WriteLine();
                    Console.WriteLine("Failure... 1 point has been subtracted from your score");
                }
                else if (headsOrTails == randomNumber)
                {
                    round++;
                    score++;

                    if (randomNumber == 1)
                    {
                        drawHeads();
                    }
                    else if (randomNumber == 2)
                    {
                        drawTails();
                    }

                    Console.WriteLine();
                    Console.WriteLine("Success! 1 point has been added to your score.");
                }
            }
        }

        public static void drawHeads()
        {
            Console.WriteLine();
            Console.WriteLine(" -------");
            Console.WriteLine("|       |");
            Console.WriteLine("| HEADS |");
            Console.WriteLine("|       |");
            Console.WriteLine(" -------");
        }

        public static void drawTails()
        {
            Console.WriteLine();
            Console.WriteLine(" -------");
            Console.WriteLine("|       |");
            Console.WriteLine("| TAILS |");
            Console.WriteLine("|       |");
            Console.WriteLine(" -------");
        }
    }
}
