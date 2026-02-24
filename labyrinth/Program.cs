using System;
using System.Text;

namespace labyrinth
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            char[,] lab =
            {
                { '#','#','#','#','#','#','#','#','#','#' },
                { '#','S','.','#','.','.','.','.','.','#' },
                { '#','#','.','#','.','#','#','#','.','#' },
                { '#','.','.','.','.','.','#','.','.','#' },
                { '#','.','#','#','#','.','#','.','#','#' },
                { '#','.','.','#','.','.','#','.','.','#' },
                { '#','#','.','#','#','.','#','#','.','#' },
                { '#','.','.','.','.','.','.','#','.','#' },
                { '#','.','#','#','#','#','.','#','Z','#' },
                { '#','#','#','#','#','#','#','#','#','#' }
            };

            int zeile = 0;
            int spalte = 0;
            for (int z = 0; z < lab.GetLength(0); z++)
            {
                for (int s = 0; s < lab.GetLength(1); s++)
                {
                    if (lab[z, s] == 'S')
                    {
                        zeile = z;
                        spalte = s;
                    }
                }
            }

            int schritte = 0;
            bool ziel = true;
            while (ziel == true)
            {
                RenderLabyrinth(lab);
                ConsoleKey key = Console.ReadKey(true).Key;

                int newZeile = zeile;
                int newSpalte = spalte;

                if (key == ConsoleKey.UpArrow) newZeile--;
                if (key == ConsoleKey.DownArrow) newZeile++;
                if (key == ConsoleKey.LeftArrow) newSpalte--;
                if (key == ConsoleKey.RightArrow) newSpalte++;

                if (lab[newZeile, newSpalte] != '#')
                {
                    if (lab[newZeile, newSpalte] == 'Z')
                    {
                        lab[zeile, spalte] = '.';
                        zeile = newZeile;
                        spalte = newSpalte;
                        lab[zeile, spalte] = 'S';
                        RenderLabyrinth(lab);
                        Console.WriteLine("🎉GEWONNEN🎉 \nDas Krankenhaus ist errecht!");
                        ziel = false;
                    }
                    if (schritte== 29)
                    {
                        Console.WriteLine("💀VERLOREN💀 - Keine Schritte mehr übrig!");
                        ziel= false;
                    }

                    lab[zeile, spalte] = '.';
                    zeile = newZeile;
                    spalte = newSpalte;
                    lab[zeile, spalte] = 'S';
                    
                    schritte++;
                    Console.WriteLine($"{ schritte,2} gegangen. Es bleiben {30-schritte,2}");
                }
            }
            Console.ReadLine();
        }


        static void RenderLabyrinth(char[,] lab)
        {
            Console.SetCursorPosition(0, 0);
            for (int z = 0; z < lab.GetLength(0); z++)
            {
                for (int s = 0; s < lab.GetLength(1); s++)
                {
                    if (lab[z, s] == '#')
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("██");
                    }
                    else if (lab[z, s] == 'Z')
                    {
                        Console.Write("🏨");
                    }
                    else if (lab[z, s] == 'S')
                    {
                        Console.Write("🦽");
                    }
                    else
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

    }
}
