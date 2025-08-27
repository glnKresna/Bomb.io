using System;

class Program
{
    // Global variables (class-level so all methods can use them)
    static Random random = new Random();
    static int height = Console.WindowHeight - 1;
    static int width = Console.WindowWidth - 5;
    static bool shouldExit = false;
    static int score = 0;

    // Player
    static int playerX = 0;
    static int playerY = 0;

    // Food
    static int foodX = 0;
    static int foodY = 0;

    // Bomb
    static int bombX = -1;
    static int bombY = -1;
    static bool bombActive = false;
    static string bomb = "!!!!!";

    // States
    static string[] states = { "('-')", "(^-^)", "(X_X)" };
    static string[] foods = { "@@@@@", "$$$$$", "#####" };
    static string player = states[0];
    static int food = 0;

    static void Main()
    {
        Console.CursorVisible = false;
        InitializeGame();

        while (!shouldExit)
        {
            if (TerminalResized())
            {
                Console.Clear();
                Console.WriteLine("Console was resized. Program exiting.");
                break;
            }

            int speed = ShouldBoost() ? 3 : 1;
            Move(false, speed);

            if (AteFood())
            {
                if (foods[food] == "$$$$$" || foods[food] == "@@@@@")
                {
                    score += 100;
                }

                ChangePlayer();

                if (ShouldFreeze())
                {
                    FreezePlayer();
                }

                ShowFood();
                ShowScore();
            }

            if (AteBomb())
                {
                    Console.Clear();
                    Console.SetCursorPosition(width / 2 - 4, height / 2);
                    Console.WriteLine("Game Over!");
                    Console.SetCursorPosition(width / 2 - 5, height / 2 + 1);
                    Console.WriteLine($"Final Score: {score}");
                    break;
                }
        }
    }

    // ============================= Methods =============================
    static bool AteFood()
    {
        return playerY == foodY && playerX >= foodX && playerX < foodX + foods[food].Length;
    }

    static bool AteBomb()
    {
        return bombActive && playerY == bombY && playerX >= bombX && playerX < bombX + bomb.Length;
    }

    static bool ShouldFreeze() => player == "(X_X)";
    static bool ShouldBoost() => player == "(^-^)";
    static bool TerminalResized() => height != Console.WindowHeight - 1 || width != Console.WindowWidth - 5;

    static void ShowFood()
    {
        if (bombActive)
        {
            Console.SetCursorPosition(bombX, bombY);
            Console.Write(new string(' ', bomb.Length));
            bombActive = false;
        }

        food = random.Next(0, foods.Length);
        foodX = random.Next(0, width - player.Length);
        foodY = random.Next(0, height - 1);

        Console.SetCursorPosition(foodX, foodY);
        Console.Write(foods[food]);

        if (random.Next(0, 5) == 0)
        {
            bombX = random.Next(0, width - bomb.Length);
            bombY = random.Next(1, height - 1);
            Console.SetCursorPosition(bombX, bombY);
            Console.Write(bomb);
            bombActive = true;
        }
    }

    static void ShowScore()
    {
        Console.SetCursorPosition(0, 0);
        Console.Write($"Score: {score}   ");
    }

    static void ChangePlayer()
    {
        player = states[food];
        Console.SetCursorPosition(playerX, playerY);
        Console.Write(player);
    }

    static void FreezePlayer()
    {
        System.Threading.Thread.Sleep(1000);
        player = states[0];
    }

    static void Move(bool terminateOnInvalid = false, int horizontalSpeed = 1)
    {
        int lastX = playerX;
        int lastY = playerY;
        ConsoleKey key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.UpArrow: playerY--; break;
            case ConsoleKey.DownArrow: playerY++; break;
            case ConsoleKey.LeftArrow: playerX -= horizontalSpeed; break;
            case ConsoleKey.RightArrow: playerX += horizontalSpeed; break;
            case ConsoleKey.Escape: shouldExit = true; break;
            default:
                if (terminateOnInvalid) shouldExit = true;
                break;
        }

        Console.SetCursorPosition(lastX, lastY);
        Console.Write(new string(' ', player.Length));

        playerX = (playerX < 0) ? 0 : (playerX >= width ? width : playerX);
        playerY = (playerY < 0) ? 0 : (playerY >= height ? height : playerY);

        if (!shouldExit)
        {
            Console.SetCursorPosition(playerX, playerY);
            Console.Write(player);
        }
    }

    static void InitializeGame()
    {
        Console.Clear();
        ShowFood();
        Console.SetCursorPosition(0, 0);
        Console.Write(player);
    }
}
