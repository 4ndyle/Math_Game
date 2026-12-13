namespace Math_Game
{
    internal class MathEngine
    {
        private bool runGame;
        private int totalPoints;

        public MathEngine()
        {
            this.runGame = true;
            this.totalPoints = 0;
        }

        public bool isRunning()
        {
            return runGame;
        }

        public int getTotalPoints()
        {
            return totalPoints;
        }

        public void playGame(string userChoice)
        {
            for (int i = 0; i < 5; i++)
            {
                int num1 = Random.Shared.Next(1, 101);
                int num2 = Random.Shared.Next(1, 101);
                int correctAnswer = 0;

                switch (userChoice)
                {
                    case "1":
                        Console.WriteLine($"{num1} + {num2} = ?");
                        correctAnswer = num1 + num2;
                        break;
                    case "2":
                        Console.WriteLine($"{num1} - {num2} = ?");
                        correctAnswer = num1 - num2;
                        break;
                    case "3":
                        Console.WriteLine($"{num1} * {num2} = ?");
                        correctAnswer = num1 * num2;
                        break;
                    case "4":
                        num1 = Random.Shared.Next(1, 11);
                        num2 = Random.Shared.Next(1, 11);
                        int dividend = num1 * num2;

                        Console.WriteLine($"{dividend} / {num2} = ?");
                        correctAnswer = dividend / num2;
                        break;
                }

                Console.Write("Answer: ");
                int userAnswer = Convert.ToInt32(Console.ReadLine().Trim());

                if (userAnswer == correctAnswer)
                {
                    Console.WriteLine("Correct!\n");
                    totalPoints++;
                }
                else
                {
                    Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}\n");
                }
            }

        }

        public string selectOperation()
        {
            HashSet<string> validChoices = new HashSet<string> { "1", "2", "3", "4", "5" };
            string userChoice = "";


            Console.Clear();
            Console.WriteLine("==============================");

            Console.WriteLine($"Total Points: {totalPoints}");
            Console.WriteLine("------------------------------");

            Console.WriteLine("Please choose an operation:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Exit");

            Console.WriteLine("==============================");
            Console.WriteLine();

            Console.Write("Enter your choice (1-5): ");

            while (!validChoices.Contains(userChoice))
            {
                userChoice = Console.ReadLine().Trim();

                if (!validChoices.Contains(userChoice))
                {
                    Console.Write("Invalid choice. Please enter a number between 1 and 5: ");
                }
            }

            Console.WriteLine();

            if (userChoice == "5")
            {
                runGame = false;
                Console.WriteLine("Thank you for playing! Goodbye!");
            }

            Console.Clear();
            return userChoice;
        }
    }
}
