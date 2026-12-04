

public class Program
{
    const int Size = 10;
    static readonly (string name, int length)[] Fleet = { ("Carrier", 5), ("Battleship", 4), ("Cruiser", 3), ("Submarine", 3), ("Destroyer", 2) };

    public static void Main()
    {
        var players = new[] { new Player(), new Player() };
        // Each player places a fleet before the first turn begins.
        for (int i = 0; i < players.Length; i++) PlaceFleet(players[i], i + 1);
        // Keep alternating turns until the winning branch ends the loop.
        for (int turn = 0; ; )
        {
            Player enemy = players[1 - turn];
            Console.Clear(); Console.WriteLine($"Player {turn + 1}'s turn. Enter a coordinate from A1 to J10.");
            Coordinate shot = ReadShot(enemy.Board); shot.SetIsHit(true);
            Boat? boat = FindBoat(enemy, shot);
            // A shot that hits no boat spends the turn and continues with the other player.
            if (boat == null)
            {
                Console.WriteLine("Miss!"); Console.WriteLine("Press Enter to pass the turn.");
                Console.ReadLine(); turn = 1 - turn;
                continue;
            }
            // A hit adds one damage point and replaces the boat with its updated state.
            int damage = boat.GetDamage() + 1;
            enemy.Boats[enemy.Boats.IndexOf(boat)] =
                new Boat(boat.GetName(), boat.GetLength(), damage, boat.GetPosition());
            Console.WriteLine($"Hit! You hit the {boat.GetName()}!");
            // Report a sinking only when this hit brings damage up to the boat's full length.
            if (damage == boat.GetLength()) Console.WriteLine($"You sunk the {boat.GetName()}!");
            // If every enemy boat is sunk, announce the winner and leave the turn loop.
            if (enemy.Boats.TrueForAll(b => b.GetDamage() >= b.GetLength()))
            {
                Console.WriteLine($"\nCONGRATULATONS! PLAYER {turn + 1} WINS!");
                Console.WriteLine("Press Enter to exit."); Console.ReadLine();
                break;
            }
            // Otherwise, the same player gets another shot.
            Console.WriteLine("Press Enter to fire again."); Console.ReadLine();
        }
    }

    static Coordinate ReadShot(Coordinate[,] board)
    {
        // Keep asking until the player supplies a valid coordinate that has not been fired on.
        while (true)
        {
            Console.Write("Fire at: "); string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (TryParseCoordinate(input, out int row, out int col))
            {
                Coordinate shot = board[row, col]; if (!shot.GetIsHit()) return shot;
                // A valid but previously used cell is rejected, so the loop asks for another shot.
                Console.WriteLine("You already fired there.");
            }
            // Malformed or out-of-range input is rejected without ending the prompt loop.
            else Console.WriteLine("Invalid coordinate. Use A1 through J10.");
        }
    }

    static bool TryParseCoordinate(string input, out int row, out int col)
    {
        row = -1;
        col = -1;
        // Reject missing/invalid row letters, non-numeric columns, and columns outside 1-10.
        if (input.Length < 2 || input[0] < 'A' || input[0] > 'J' ||
            !int.TryParse(input.Substring(1), out int column) || column is < 1 or > Size)
            return false;

        // Convert the user-facing A1-J10 coordinate to zero-based board indices.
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
            // Retry this boat's placement until it passes input, bounds, and overlap checks.
            while (true)
            {
                PrintPlacementBoard(occupied);
                Console.WriteLine($"Place the {name} (length {length}).");
                Console.Write("Enter its starting coordinate and direction (for example, A1 H or A1 V): ");
                string[] parts = (Console.ReadLine() ?? "").Trim().ToUpperInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                // Reject anything other than one coordinate and a valid H/V direction.
                if (parts.Length != 2 || !TryParseCoordinate(parts[0], out int row, out int col) ||
                    (parts[1] != "H" && parts[1] != "V"))
                {
                    Console.WriteLine("Invalid placement. Enter a coordinate from A1 to J10, then H or V.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                // Vertical placements advance rows; horizontal placements advance columns.
                int dr = parts[1] == "V" ? 1 : 0;
                int dc = parts[1] == "H" ? 1 : 0;
                // Reject a placement whose final cell would fall outside the board.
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
                    // Any occupied cell makes the entire proposed placement invalid.
                    if (occupied[row + i * dr, col + i * dc]) overlaps = true;
                // Retry instead of placing a boat on top of an existing one.
                if (overlaps)
                {
                    Console.WriteLine("That placement overlaps another boat.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                // Mark each cell occupied and store the matching board coordinates on the boat.
                var cells = new Coordinate[length];
                for (int i = 0; i < length; i++)
                {
                    occupied[row + i * dr, col + i * dc] = true;
                    cells[i] = p.Board[row + i * dr, col + i * dc];
                }
                p.Boats.Add(new Boat(name, length, 0, cells));
                Console.Clear();
                // This boat is valid, so leave its retry loop and proceed to the next fleet entry.
                break;
            }
        }

        PrintPlacementBoard(occupied);
        Console.WriteLine($"Player {playerNumber}, your fleet is ready.");
        // Only the first player needs to hand the device over; the last player proceeds to the game.
        if (playerNumber < 2)
        {
            Console.WriteLine("Press Enter to pass the device to the next player.");
            Console.ReadLine();
        }
    }

    static void PrintPlacementBoard(bool[,] occupied)
    {
        Console.Write("   ");
        // Print numbered columns, then each lettered row and its occupied/empty cells.
        for (int col = 1; col <= Size; col++) Console.Write($"{col,2} ");
        Console.WriteLine();
        for (int row = 0; row < Size; row++)
        {
            Console.Write($"{(char)('A' + row)}  ");
            for (int col = 0; col < Size; col++)
                // Show occupied cells as # and unoccupied cells as dots.
                Console.Write(occupied[row, col] ? " # " : " . ");
            Console.WriteLine();
        }
    }

    static Boat? FindBoat(Player p, Coordinate shot)
    {
        // Return the boat containing this exact board cell; null means the shot hit water.
        foreach (Boat b in p.Boats) foreach (Coordinate cell in b.GetPosition()) if (ReferenceEquals(cell, shot)) return b;
        return null;
    }

    sealed class Player
    {
        public Coordinate[,] Board = new Coordinate[Size, Size]; public List<Boat> Boats = new List<Boat>();
        public Player()
        {
            // Initialize every board cell with its displayed row/column and an un-fired state.
            for (int r = 0; r < Size; r++) for (int c = 0; c < Size; c++)
                Board[r, c] = new Coordinate(new[] { ((char)('A' + r)).ToString(), (c + 1).ToString() }, false);
        }
    }
}
