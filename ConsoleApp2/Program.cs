using System;
using System.Reflection.Metadata;
using static System.Console;
namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            CursorVisible = false;
            char[,] map = {
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
                { '#', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '#' },
                { '#', ' ', '#', '#', '#', '#', '#', '#', ' ', '#' },
                { '#', ' ', '#', ' ', ' ', ' ', ' ', '#', ' ', '#' },
                { '#', ' ', '#', ' ', '#', '#', ' ', '#', ' ', '#' },
                { '#', ' ', '#', ' ', '#', '#', ' ', '#', ' ', '#' },
                { '#', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '#' },
                { '#', ' ', ' ', ' ', ' ', ' ', 'X', ' ', ' ', '#' },
                { '#', 'X', ' ', 'X', '#', ' ', 'X', ' ', 'X', '#' },
                { '#', ' ', ' ', ' ', '#', ' ', 'X', ' ', ' ', '#' },
                { '#', ' ', ' ', ' ', '#', ' ', ' ', ' ', ' ', '#' },
                { '#', ' ', ' ', ' ', '#', ' ', ' ', ' ', ' ', '#' },
                { '#', ' ', ' ', ' ', '#', ' ', ' ', ' ', ' ', '#' },
                { '#', 'X', 'X', ' ', '#', ' ', ' ', ' ', 'X', '#' },
                { '#', ' ', ' ', ' ', '#', ' ', ' ', ' ', ' ', '#' },
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
            };
            int UserX = 1;
            int UserY = 1;
            char[] bag = new char[1];


            while (true)
            {
                SetCursorPosition(0, 20);
                Write("Bag: ");
                for (int i = 0; i < bag.Length; i++)
                {
                    Write(bag[i] + " ");
                }

                SetCursorPosition(0, 0);
                for (int y = 0; y < map.GetLength(0); y++)
                {
                    for (int x = 0; x < map.GetLength(1); x++)
                    {
                        Write(map[y, x]);
                    }
                    WriteLine();

                }
                SetCursorPosition(UserX, UserY);
                Write('@');
                ConsoleKeyInfo charKey = ReadKey();
                switch (charKey.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (map[UserY - 1, UserX] != '#')
                        {
                            UserY--;
                        }
                        break;
                        case ConsoleKey.DownArrow:
                        if (map[UserY + 1, UserX] != '#')
                        {
                            UserY++;
                        }
                        break;
                        case ConsoleKey.LeftArrow:
                        if (map[UserY, UserX - 1] != '#')
                        {
                            UserX--;
                        }
                        break;
                        case ConsoleKey.RightArrow:
                        if (map[UserY, UserX + 1] != '#')
                        {
                            UserX++;
                        }
                        break;


                }

                if (map[UserY, UserX] == 'X')
                {
                    
                    map[UserY, UserX] = 'O';
                    char[] tempbag = new char[bag.Length + 1];
                    for(int i = 0; i < bag.Length;i ++ )
                    {
                        tempbag[i] = bag[i];
                    }
                    tempbag[tempbag.Length - 1] = 'X';
                    bag = tempbag;
                }

                Console.Clear();


            }
        }
    }
}