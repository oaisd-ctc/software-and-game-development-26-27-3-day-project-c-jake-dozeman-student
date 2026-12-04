

public class Program
{
    const int Size = 10;
    static readonly (string name, int length)[] Fleet = { ("Carrier", 5), ("Battleship", 4), ("Cruiser", 3), ("Submarine", 3), ("Destroyer", 2) };

    public static void Main()
    {
        var players = new[] { new Player(), new Player() };
        for (int i = 0; i < players.Length; i++) PlaceFleet(players[i], i + 1);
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
            if (TryParseCoordinate(input, out int row, out int col))
            {
                Coordinate shot = board[row, col]; if (!shot.GetIsHit()) return shot;
                Console.WriteLine("You already fired there.");
            }
            else Console.WriteLine("Invalid coordinate. Use A1 through J10.");
        }
    }

    static bool TryParseCoordinate(string input, out int row, out int col)
    {
        row = -1;
        col = -1;
        if (input.Length < 2 || input[0] < 'A' || input[0] > 'J' ||
            !int.TryParse(input.Substring(1), out int column) || column is < 1 or > Size)
            return false;

        row = input[0] - 'A';
        col = column - 1;
        return true;
    }

    static void PlaceFleet(Player p, int playerNumber)
    {
        Console.Clear();
        Console.WriteLine($"Player {playerNumber}, place your boats.");
        var occupied = new bool[Size, Size];
        foreach (var (name, length) in Fleet)
        {
            while (true)
            {
                PrintPlacementBoard(occupied);
                Console.WriteLine($"Place the {name} (length {length}).");
                Console.Write("Enter its starting coordinate and direction (for example, A1 H or A1 V): ");
                string[] parts = (Console.ReadLine() ?? "").Trim().ToUpperInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2 || !TryParseCoordinate(parts[0], out int row, out int col) ||
                    (parts[1] != "H" && parts[1] != "V"))
                {
                    Console.WriteLine("Invalid placement. Enter a coordinate from A1 to J10, then H or V.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                int dr = parts[1] == "V" ? 1 : 0;
                int dc = parts[1] == "H" ? 1 : 0;
                if (row + (length - 1) * dr >= Size || col + (length - 1) * dc >= Size)
                {
                    Console.WriteLine("That boat would extend beyond the edge of the board.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                bool overlaps = false;
                for (int i = 0; i < length; i++)
                    if (occupied[row + i * dr, col + i * dc]) overlaps = true;
                if (overlaps)
                {
                    Console.WriteLine("That placement overlaps another boat.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                var cells = new Coordinate[length];
                for (int i = 0; i < length; i++)
                {
                    occupied[row + i * dr, col + i * dc] = true;
                    cells[i] = p.Board[row + i * dr, col + i * dc];
                }
                p.Boats.Add(new Boat(name, length, 0, cells));
                Console.Clear();
                break;
            }
        }

        PrintPlacementBoard(occupied);
        Console.WriteLine($"Player {playerNumber}, your fleet is ready.");
        if (playerNumber < 2)
        {
            Console.WriteLine("Press Enter to pass the device to the next player.");
            Console.ReadLine();
        }
    }

    static void PrintPlacementBoard(bool[,] occupied)
    {
        Console.Write("   ");
        for (int col = 1; col <= Size; col++) Console.Write($"{col,2} ");
        Console.WriteLine();
        for (int row = 0; row < Size; row++)
        {
            Console.Write($"{(char)('A' + row)}  ");
            for (int col = 0; col < Size; col++)
                Console.Write(occupied[row, col] ? " # " : " . ");
            Console.WriteLine();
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
