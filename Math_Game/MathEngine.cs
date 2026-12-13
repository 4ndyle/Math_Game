namespace Math_Game
{
    internal class MathEngine
    {
        private bool runGame;
        private int totalPoints;
        private List<int> pointsHistory;

        public MathEngine()
        {
            this.runGame = true;
            this.totalPoints = 0;
            this.pointsHistory = new List<int>();
        }

        public bool isRunning()
        {
            return runGame;
        }

        public int getTotalPoints()
        {
            return totalPoints;
        }

        public void printOptions()
        {
            Console.Clear();
            Console.WriteLine("==============================");
            Console.WriteLine($"Select an option below: ");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Please choose an operation:");
            Console.WriteLine("1. Play Game");
            Console.WriteLine("2. View Point History");
            Console.WriteLine("3. Exit");
            Console.WriteLine("==============================\n");

            string[] validChoices = { "1", "2", "3" };
            string userChoice = "";

            while (!validChoices.Contains(userChoice)) {
                Console.Write("Enter your choice (1-3): ");
                userChoice = Console.ReadLine().Trim();
            }

            switch (userChoice) {
                case "1":
                    string operationChoice = selectOperation();
                    playGame(operationChoice);
                    break;
                case "2":
                    printPointsHistory();
                    break;
                case "3":
                    runGame = false;
                    Console.WriteLine("Thank you for playing! Goodbye!");
                    break;
            }   
        }

        public void printPointsHistory()
        {
            Console.Clear();
            Console.WriteLine("Points History:\n");

            for (int i = 0; i < pointsHistory.Count; i++)
            {
                Console.WriteLine($"Game {i+1}: {pointsHistory[i]} points");
            }

            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();

            printOptions();
        }

        public void playGame(string userChoice)
        {

            for (int i = 0; i < 5; i++)
            {
                int num1 = Random.Shared.Next(1, 11);
                int num2 = Random.Shared.Next(1, 11);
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
                        int dividend = num1 * num2;

                        Console.WriteLine($"{dividend} / {num2} = ?");
                        correctAnswer = dividend / num2;
                        break;
                }

                Console.Write("Answer: ");
                int userAnswer;

                while (!int.TryParse(Console.ReadLine().Trim(), out userAnswer))
                {
                    Console.Write("Invalid input. Please enter a valid number: ");
                }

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

            pointsHistory.Add(totalPoints);
            resetGame();
        }

        public void resetGame()
        {
            Console.WriteLine($"Your total points for this round: {totalPoints}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            totalPoints = 0;

            printOptions();
        }

        public string selectOperation()
        {

            Console.Clear();
            Console.WriteLine("==============================");
            Console.WriteLine($"Total Points: {totalPoints}");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Please choose an operation:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("==============================\n");

            HashSet<string> validChoices = new HashSet<string> { "1", "2", "3", "4" };
            string userChoice = "";

            while (!validChoices.Contains(userChoice))
            {
                Console.Write("Enter your choice (1-4): ");
                userChoice = Console.ReadLine().Trim();

                if (!validChoices.Contains(userChoice))
                {
                    Console.Write("Invalid choice. Please enter a number between 1 and 5: ");
                }
            }

            Console.Clear();
            return userChoice;
        }
    }
}
