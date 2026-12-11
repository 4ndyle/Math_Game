Console.WriteLine("==============================");
Console.WriteLine("Welcome to the Math Game!");
Console.WriteLine("==============================");

bool runGame = true;
int totalPoints = 0;

while (runGame) {
    string userChoice = printOptions();
    playGame(userChoice);
}

string printOptions()
{
    HashSet<string> validChoices = new HashSet<string> { "1", "2", "3", "4", "5" };
    string userChoice = "";

    while (!validChoices.Contains(userChoice))
    {
        Console.WriteLine();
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
        userChoice = Console.ReadLine().Trim();

        if (!validChoices.Contains(userChoice))
        {
            Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
        }

        Console.WriteLine();
    }

    return userChoice;
}

void playGame(string userChoice)
{
    if (userChoice == "5")
    {
        runGame = false;
        Console.WriteLine("Thank you for playing! Goodbye!");
        return;
    }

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

    if (userAnswer == correctAnswer){
        Console.WriteLine("Correct!");
        totalPoints++;
    }
    else
    {
        Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}");
    }
}