using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBOY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField();

            field.AddShip(new Ship("Линкор", 4, 1, 1, true));
            field.AddShip(new Ship("Крейсер", 3, 3, 3, false));
            field.AddShip(new Ship("Эсминец 1", 2, 6, 9, true));
            field.AddShip(new Ship("Эсминец 2", 2, 9, 2, false));

            if (field.ships.Count == 0)
            {
                Console.WriteLine("ВНИМАНИЕ: Корабли не добавились на поле!");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Начальное поле:");
            field.PrintField(false);

            Console.WriteLine("\nНажми Enter, чтобы начать игру...");
            Console.ReadLine();

            int totalShots = 0;

            while (field.AllShipsDestroyed() == false)
            {
                Console.Clear();
                field.PrintField(true);

                Console.WriteLine();
                Console.Write("Введи X и Y для выстрела (через пробел): ");
                string input = Console.ReadLine();

                if (input == null || input == "")
                    continue;

                string[] parts = input.Split(' ');

                if (parts.Length != 2)
                {
                    Console.WriteLine("Нужно ввести ровно два числа!");
                    Console.ReadLine();
                    continue;
                }

                int x = 0;
                int y = 0;

                try
                {
                    x = Convert.ToInt32(parts[0]);
                    y = Convert.ToInt32(parts[1]);
                }
                catch
                {
                    Console.WriteLine("Ошибка: Вводи только числа!");
                    Console.ReadLine();
                    continue;
                }

                totalShots = totalShots + 1;
                bool hit = field.ReceiveShot(x, y);

                if (hit == true)
                {
                    Console.WriteLine("Результат: ПОПАДАНИЕ!");
                }
                else Console.WriteLine("Результат: ПРОМАХ!");

                Console.WriteLine("Нажми Enter для продолжения");
                Console.ReadLine();
            }

            Console.Clear();
            field.PrintField(false);
            Console.WriteLine("\nПобеда! Все корабли уничтожены!");
            Console.WriteLine("Всего выстрелов: " + totalShots);
            Console.ReadLine();
        }
    }

    class Ship
    {
        public string Type;
        public int Length;
        public int StartX;
        public int StartY;
        public bool IsHorizontal;
        public int Hits;

        public Ship(string type, int length, int startX, int startY, bool isHorizontal)
        {
            Type = type;
            Length = length;
            StartX = startX;
            StartY = startY;
            IsHorizontal = isHorizontal;
            Hits = 0;
        }

        public bool Hit()
        {
            Hits = Hits + 1;
            if (Hits == Length)
            {
                return true;
            }
            return false;
        }

        public string GetShipType()
        {
            return Type;
        }

        public void DisplayStatus()
        {
            Console.WriteLine($"{Type} :  {Hits}  из  {Length}  палуб повреждено");
        }
    }
    class GameField
    {
        public int Size = 10;
        public Ship[,] grid;
        public List<Ship> ships;
        public char[,] shots;

        public GameField()
        {
            grid = new Ship[Size, Size];
            ships = new List<Ship>();
            shots = new char[Size, Size];

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    shots[y, x] = '~';
                }
            }
        }

        public bool AddShip(Ship ship)
        {
            for (int i = 0; i < ship.Length; i++)
            {
                int x = ship.StartX;
                int y = ship.StartY;

                if (ship.IsHorizontal == true)
                {
                    x = x + i;
                }
                else
                {
                    y = y + i;
                }

                if (x < 0 || x >= Size || y < 0 || y >= Size)
                {
                    return false;
                }

                if (grid[y, x] != null)
                {
                    return false;
                }
            }

            for (int i = 0; i < ship.Length; i++)
            {
                int x = ship.StartX;
                int y = ship.StartY;

                if (ship.IsHorizontal == true)
                {
                    x = x + i;
                }
                else
                {
                    y = y + i;
                }

                grid[y, x] = ship;
            }

            ships.Add(ship);
            return true;
        }

        public bool ReceiveShot(int x, int y)
        {
            int gridX = x - 1;
            int gridY = y - 1;

            if (gridX < 0 || gridX >= Size || gridY < 0 || gridY >= Size)
            {
                Console.WriteLine("Выстрел за пределы поля!");
                return false;
            }

            if (grid[gridY, gridX] == null)
            {
                shots[gridY, gridX] = 'o';
                return false;
            }
            else
            {
                shots[gridY, gridX] = '#';
                Ship hitShip = grid[gridY, gridX];

                hitShip.DisplayStatus();
                bool isDestroyed = hitShip.Hit();

                if (isDestroyed == true)
                {
                    Console.WriteLine("Уничтожен корабль: " + hitShip.GetShipType());
                }

                return true;
            }
        }

        public bool AllShipsDestroyed()
        {
            foreach (Ship s in ships)
            {
                if (s.Hits < s.Length)
                {
                    return false;
                }
            }
            return true;
        }

        public void PrintField(bool hideShips)
        {
            Console.Write("0  ");
            for (int i = 1; i <= Size; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            for (int y = 0; y < Size; y++)
            {
                int rowNum = y + 1;

                if (rowNum < 10)
                {
                    Console.Write(rowNum + "  ");
                }
                else
                {
                    Console.Write(rowNum + " ");
                }

                for (int x = 0; x < Size; x++)
                {
                    char symbol = shots[y, x];

                    if (hideShips == false)
                    {
                        if (grid[y, x] != null && symbol == '~')
                        {
                            symbol = 'S';
                        }
                    }

                    Console.Write(symbol + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
