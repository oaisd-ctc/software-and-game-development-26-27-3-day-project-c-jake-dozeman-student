

public class Program
{
    const int Size = 10;
    static readonly (string name, int length)[] Fleet = { ("Carrier", 5), ("Battleship", 4), ("Cruiser", 3), ("Submarine", 3), ("Destroyer", 2) };

    public static void Main()
    {
        var players = new[] { new Player(), new Player() }; foreach (Player p in players) PlaceFleet(p);
        for (int turn = 0; ; )
        {
            Player enemy = players[1 - turn];
            Console.Clear(); Console.WriteLine($"Player {turn + 1}'s turn. Enter a coordinate from A1 to J10.");
            Coordinate shot = ReadShot(enemy.Board); shot.SetIsHit(true);
            Boat? boat = FindBoat(enemy, shot);
            if (boat == null)
            {
                Console.WriteLine("Miss!"); Console.WriteLine("Press Enter to pass the turn.");
                Console.ReadLine(); turn = 1 - turn;
                continue;
            }
            int damage = boat.GetDamage() + 1;
            enemy.Boats[enemy.Boats.IndexOf(boat)] =
                new Boat(boat.GetName(), boat.GetLength(), damage, boat.GetPosition());
            Console.WriteLine($"Hit! You hit the {boat.GetName()}!");
            if (damage == boat.GetLength()) Console.WriteLine($"You sunk the {boat.GetName()}!");
            if (enemy.Boats.TrueForAll(b => b.GetDamage() >= b.GetLength()))
            {
                Console.WriteLine($"\nCONGRATULATONS! PLAYER {turn + 1} WINS!");
                Console.WriteLine("Press Enter to exit."); Console.ReadLine();
                break;
            }
            Console.WriteLine("Press Enter to fire again."); Console.ReadLine();
        }
    }

    static Coordinate ReadShot(Coordinate[,] board)
    {
        while (true)
        {
            Console.Write("Fire at: "); string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (input.Length >= 2 && input[0] >= 'A' && input[0] <= 'J' &&
                int.TryParse(input.Substring(1), out int col) && col is >= 1 and <= Size)
            {
                Coordinate shot = board[input[0] - 'A', col - 1]; if (!shot.GetIsHit()) return shot;
                Console.WriteLine("You already fired there.");
            }
            else Console.WriteLine("Invalid coordinate. Use A1 through J10.");
        }
    }

    static void PlaceFleet(Player p)
    {
        var occupied = new bool[Size, Size];
        foreach (var (name, length) in Fleet)
        {
            int row, col, dr, dc; Coordinate[] cells; bool valid;
            do
            {
                bool vertical = Random.Shared.Next(2) == 0;
                dr = vertical ? 1 : 0; dc = vertical ? 0 : 1;
                row = Random.Shared.Next(vertical ? Size - length + 1 : Size);
                col = Random.Shared.Next(vertical ? Size : Size - length + 1);
                cells = new Coordinate[length]; valid = true;
                for (int i = 0; i < length; i++)
                {
                    cells[i] = p.Board[row + i * dr, col + i * dc];
                    if (occupied[row + i * dr, col + i * dc]) valid = false;
                }
            } while (!valid);
            for (int i = 0; i < length; i++) occupied[row + i * dr, col + i * dc] = true; p.Boats.Add(new Boat(name, length, 0, cells));
        }
    }

    static Boat? FindBoat(Player p, Coordinate shot)
    {
        foreach (Boat b in p.Boats) foreach (Coordinate cell in b.GetPosition()) if (ReferenceEquals(cell, shot)) return b;
        return null;
    }

    sealed class Player
    {
        public Coordinate[,] Board = new Coordinate[Size, Size]; public List<Boat> Boats = new List<Boat>();
        public Player()
        {
            for (int r = 0; r < Size; r++) for (int c = 0; c < Size; c++)
                Board[r, c] = new Coordinate(new[] { ((char)('A' + r)).ToString(), (c + 1).ToString() }, false);
        }
    }
}
﻿public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, and welcome to C# Battleship.");
    }

    static void PlaceBoats()
    {
        string[,] p1Board = new string[10, 10];
        string[,] p2Board = new string[10, 10];

        

    }
}
