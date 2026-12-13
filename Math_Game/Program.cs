using Math_Game;

Console.WriteLine("==============================");
Console.WriteLine("Welcome to the Math Game!");
Console.WriteLine("==============================");

MathEngine mathEngine = new MathEngine();

while (mathEngine.isRunning()) {
    string userChoice = mathEngine.selectOperation();

    mathEngine.playGame(userChoice);
}

