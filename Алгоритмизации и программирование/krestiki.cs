using System;
using System.Collections.Generic;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] board = { "1", "2", "3", "4", "5", "6", "7", "8", "9" };

            int[][] winCombos =
            {
                new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
                new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
                new[]{0,4,8}, new[]{2,4,6}
            };

            void DrawBoard()
            {
                Console.WriteLine($"{board[0]} | {board[1]} | {board[2]}");
                Console.WriteLine("----------");
                Console.WriteLine($"{board[3]} | {board[4]} | {board[5]}");
                Console.WriteLine("----------");
                Console.WriteLine($"{board[6]} | {board[7]} | {board[8]}\n\n");
            }

            bool WinOrNo()
            {
                foreach (var w in winCombos)
                {
                    if (board[w[0]] == board[w[1]] && board[w[1]] == board[w[2]])
                        return true;
                }
                return false;
            }

            (bool, int) Blocked()
            {
                foreach (var w in winCombos)
                {
                    int a = w[0], b = w[1], c = w[2];

                    if (board[a] == "o" && board[b] == "o" && board[c] != "x") return (true, c);
                    if (board[b] == "o" && board[c] == "o" && board[a] != "x") return (true, a);
                    if (board[a] == "o" && board[c] == "o" && board[b] != "x") return (true, b);

                    if (board[a] == "x" && board[b] == "x" && board[c] != "o") return (true, c);
                    if (board[b] == "x" && board[c] == "x" && board[a] != "o") return (true, a);
                    if (board[a] == "x" && board[c] == "x" && board[b] != "o") return (true, b);
                }

                int[] imba = { 0, 2, 6, 8, 4 };
                Random rnd = new Random();

                for (int i = 0; i < imba.Length; i++)
                {
                    int r = rnd.Next(imba.Length);
                    (imba[i], imba[r]) = (imba[r], imba[i]);
                }

                if (board[4] != "x" && board[4] != "o") return (true, 4);

                foreach (int i in imba)
                {
                    if (board[i] != "x" && board[i] != "o") return (true, i);
                }

                return (false, -1);
            }

            void play()
            {
                string player = "x";
                byte total = 0;
                bool er = false;

                while (true)
                {
                    Console.Clear();
                    DrawBoard();

                    if (er)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный ввод");
                        Console.ResetColor();
                        er = false;
                    }

                    if (total == 9)
                    {
                        Console.WriteLine("Ничья");
                        break;
                    }

                    if (WinOrNo())
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(player == "x" ? "Игрок 'o' выиграл!" : "Игрок 'x' выиграл!");
                        Console.ResetColor();
                        break;
                    }

                    if (player == "o")
                    {
                        var (can, pos) = Blocked();
                        if (can)
                        {
                            board[pos] = "o";
                        }
                        else
                        {
                            List<int> free = new List<int>();
                            for (int i = 0; i < 9; i++)
                                if (char.IsDigit(board[i][0]))
                                    free.Add(i);

                            Random R = new Random();
                            int pick = free[R.Next(free.Count)];
                            board[pick] = "o";
                        }

                        player = "x";
                        total++;
                        continue;
                    }

                    Console.WriteLine($"Ход игрока {player}");
                    string xod = Console.ReadLine();

                    bool found = false;
                    foreach (string cell in board)
                    {
                        if (cell == xod)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        board[Convert.ToByte(xod) - 1] = "x";
                        player = "o";
                        total++;
                    }
                    else er = true;
                }

                Console.WriteLine("Сыграем еще? Enter - да, любая клавиша для выхода");
                string again = Console.ReadLine().ToLower();
                if (again == "")
                {
                    for (byte i = 1; i < 10; i++)
                        board[i - 1] = i.ToString();

                    play();
                }
                else Console.WriteLine("Пока");
            }
            play();
        }
    }
}
