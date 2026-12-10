Console.WriteLine("==============================");
Console.WriteLine("Welcome to the Math Game!");
Console.WriteLine("==============================");

bool playGame = true;
int totalPoints = 0;

while (playGame) {
    printOptions();
    string userChoice = Console.ReadLine();
    Console.WriteLine();

    switch (userChoice)
    {
        case "1":
            addition();
            break;
        case "2":
            subraction();
            break;
        case "3":
            multiplication();
            break;
        case "4":
            division();
            break;
        case "5":
            Console.WriteLine("Thank you for playing! Goodbye!");
            playGame = false;
            break;
    }

}

void printOptions()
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
}

void addition()
{
    int num1 = Random.Shared.Next(1, 101);
    int num2 = Random.Shared.Next(1, 101);
    int correctAnswer = num1 + num2;

    Console.WriteLine($"{num1} + {num2} = ?");
    Console.Write("Answer: ");
    int userAnswer = Convert.ToInt32(Console.ReadLine().Trim());
    
    if (userAnswer == correctAnswer)
    {
        Console.WriteLine("Correct!");
        totalPoints++;
    }
    else
    {
        Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}");
    }
}

void subraction()
{
    int num1 = Random.Shared.Next(1, 101);
    int num2 = Random.Shared.Next(1, 101);
    int correctAnswer = num1 - num2;

    Console.WriteLine($"{num1} - {num2} = ?");
    Console.Write("Answer: ");
    int userAnswer = Convert.ToInt32(Console.ReadLine().Trim());

    if (userAnswer == correctAnswer)
    {
        Console.WriteLine("Correct!");
        totalPoints++;
    }
    else
    {
        Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}");
    }
}

void multiplication()
{
    int num1 = Random.Shared.Next(1, 101);
    int num2 = Random.Shared.Next(1, 101);
    int correctAnswer = num1 * num2;

    Console.WriteLine($"{num1} * {num2} = ?");
    Console.Write("Answer: ");
    int userAnswer = Convert.ToInt32(Console.ReadLine().Trim());

    if (userAnswer == correctAnswer)
    {
        Console.WriteLine("Correct!");
        totalPoints++;
    }
    else
    {
        Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}");
    }
}

void division()
{
    int num1 = Random.Shared.Next(1, 11);
    int num2 = Random.Shared.Next(1, 11);
    int dividend = num1 * num2;
    int correctAnswer = dividend / num2;

    Console.WriteLine($"{dividend} / {num2} = ?");
    Console.Write("Answer: ");
    int userAnswer = Convert.ToInt32(Console.ReadLine().Trim());

    if (userAnswer == correctAnswer)
    {
        Console.WriteLine("Correct!");
        totalPoints++;
    }
    else
    {
        Console.WriteLine($"Incorrect! The correct answer is {correctAnswer}");
    }
}