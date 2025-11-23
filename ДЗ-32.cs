using System;

class Program
{
    private const char PlayerSymbol = '@';
    private const char WallSymbol = '#';
    private const char EmptySymbol = ' ';
    private const char TreasureSymbol = '$';
    private const char DoorSymbol = 'D';

    static void Main()
    {
        char[,] map = {
            { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
            { '#', '@', ' ', ' ', ' ', '#', ' ', ' ', '$', '#' },
            { '#', '#', '#', ' ', '#', '#', ' ', '#', ' ', '#' },
            { '#', ' ', ' ', ' ', ' ', ' ', '$', '#', ' ', '#' },
            { '#', '$', '#', '#', '#', '#', ' ', '#', ' ', '#' },
            { '#', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '#' },
            { '#', '#', '#', '#', '#', '#', '#', '#', 'D', '#' },
            { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' }
        };

        int playerX = 1;
        int playerY = 1;
        bool isPlaying = true;

        while (isPlaying)
        {
            Console.Clear();
            DisplayMap(map);
            Console.WriteLine("\nУправление: W - вверх, S - вниз, A - влево, D - вправо, Q - выход");
            Console.Write("Введите команду: ");

            char input = Console.ReadKey().KeyChar;
            Console.WriteLine();

            int newX = playerX;
            int newY = playerY;

            switch (char.ToLower(input))
            {
                case 'w':
                    newY--;
                    break;
                case 's':
                    newY++;
                    break;
                case 'a':
                    newX--;
                    break;
                case 'd':
                    newX++;
                    break;
                case 'q':
                    isPlaying = false;
                    Console.WriteLine("Выход из игры!");
                    continue;
                default:
                    Console.WriteLine("Неверная команда!");
                    Console.ReadKey();
                    continue;
            }

            if (CanMoveTo(map, newX, newY))
            {
                map[playerY, playerX] = EmptySymbol;
                playerX = newX;
                playerY = newY;

                if (map[playerY, playerX] == TreasureSymbol)
                {
                    Console.WriteLine(" Вы нашли сокровище!");
                    Console.ReadKey();
                }
                else if (map[playerY, playerX] == DoorSymbol)
                {
                    Console.WriteLine(" Вы нашли выход! Победа!");
                    Console.ReadKey();
                    isPlaying = false;
                    continue;
                }

                map[playerY, playerX] = PlayerSymbol;
            }
            else
            {
                Console.WriteLine("Нельзя пройти сквозь стену!");
                Console.ReadKey();
            }
        }
    }

    static void DisplayMap(char[,] map)
    {
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                Console.Write(map[y, x]);
                Console.Write(' ');
            }
            Console.WriteLine();
        }
    }

    static bool CanMoveTo(char[,] map, int x, int y)
    {
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);

        if (x < 0 || x >= cols || y < 0 || y >= rows)
        {
            return false;
        }

        char targetCell = map[y, x];

        return targetCell != WallSymbol;
    }
}