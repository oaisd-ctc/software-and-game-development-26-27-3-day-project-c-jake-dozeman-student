

public class Program
{
    const int Size = 10;
    static readonly (string name, int length)[] Fleet = { ("Carrier", 5), ("Battleship", 4), ("Cruiser", 3), ("Submarine", 3), ("Destroyer", 2), ("The Luyk Boat", 5), ("The Reid Boat", 5) };

    public static void Main()
    {
        var players = new[] { new Player(), new Player() };
        // Each player places a fleet before the first turn begins.
        for (int i = 0; i < players.Length; i++) PlaceFleet(players[i], i + 1);
        // Keep alternating turns until the winning branch ends the loop.
        for (int turn = 0; ; )
        {
            Player enemy = players[1 - turn];
            Console.Clear();
            Console.WriteLine($"Player {turn + 1}'s turn.");
            PrintTurnBoards(players[turn], enemy);
            Console.WriteLine("Enter a coordinate from A1 to J10.");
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
            // A hit spends the player's turn just like a miss, with no bonus turn.
            Console.WriteLine("Press Enter to pass the turn."); Console.ReadLine();
            turn = 1 - turn;
        }
    }

    static void PrintTurnBoards(Player player, Player opponent)
    {
        Console.WriteLine("\nYour board:");
        PrintBoard(player, showShips: true);
        Console.WriteLine("\nOpponent's board (ships hidden):");
        PrintBoard(opponent, showShips: false);
        Console.WriteLine("Legend: # = your unhit ship, X = hit ship, O = missed shot, . = unknown");
    }

    static void PrintBoard(Player player, bool showShips)
    {
        Console.Write("   ");
        for (int col = 1; col <= Size; col++) Console.Write($"{col,2} ");
        Console.WriteLine();

        for (int row = 0; row < Size; row++)
        {
            Console.Write($"{(char)('A' + row)}  ");
            for (int col = 0; col < Size; col++)
            {
                Coordinate cell = player.Board[row, col];
                Boat? boat = FindBoat(player, cell);
                string symbol = cell.GetIsHit()
                    ? boat == null ? "O" : "X"
                    : showShips && boat != null ? "#" : ".";
                Console.Write($" {symbol} ");
            }
            Console.WriteLine();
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
            bool isLuykBoat = name == "The Luyk Boat";
            bool isReidBoat = name == "The Reid Boat";
            bool isSpecialBoat = isLuykBoat || isReidBoat;
            // Retry this boat's placement until it passes input, bounds, and overlap checks.
            while (true)
            {
                PrintPlacementBoard(occupied);
                Console.WriteLine($"Place the {name} (length {length}).");
                Console.Write(isSpecialBoat
                    ? $"Enter the top-left coordinate of its bounding box and the direction {(isReidBoat ? "it points" : "its opening faces")} (U/D/L/R): "
                    : "Enter its starting coordinate and direction (for example, A1 H or A1 V): ");
                string[] parts = (Console.ReadLine() ?? "").Trim().ToUpperInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                bool validDirection = parts.Length == 2 &&
                    (isSpecialBoat
                        ? parts[1] == "U" || parts[1] == "D" || parts[1] == "L" || parts[1] == "R"
                        : parts[1] == "H" || parts[1] == "V");
                // Reject anything other than one coordinate and a valid direction for this boat.
                if (parts.Length != 2 || !TryParseCoordinate(parts[0], out int row, out int col) ||
                    !validDirection)
                {
                    Console.WriteLine(isSpecialBoat
                        ? "Invalid placement. Enter a coordinate from A1 to J10, then U, D, L, or R."
                        : "Invalid placement. Enter a coordinate from A1 to J10, then H or V.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                (int row, int col)[] offsets = GetPlacementOffsets(length, parts[1], isLuykBoat, isReidBoat);
                bool outOfBounds = false;
                foreach (var (rowOffset, colOffset) in offsets)
                    if (row + rowOffset < 0 || row + rowOffset >= Size ||
                        col + colOffset < 0 || col + colOffset >= Size)
                        outOfBounds = true;
                // Reject any placement with a cell outside the board.
                if (outOfBounds)
                {
                    Console.WriteLine("That boat would extend beyond the edge of the board.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                bool overlaps = false;
                foreach (var (rowOffset, colOffset) in offsets)
                    // Any occupied cell makes the entire proposed placement invalid.
                    if (occupied[row + rowOffset, col + colOffset]) overlaps = true;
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
                var cells = new Coordinate[offsets.Length];
                for (int i = 0; i < offsets.Length; i++)
                {
                    int cellRow = row + offsets[i].row;
                    int cellCol = col + offsets[i].col;
                    occupied[cellRow, cellCol] = true;
                    cells[i] = p.Board[cellRow, cellCol];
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

    static (int row, int col)[] GetPlacementOffsets(int length, string direction, bool isLuykBoat, bool isReidBoat)
    {
        if (isLuykBoat)
        {
            // The original Luyk Boat is a five-cell U shape.
            return direction switch
            {
                "U" => new[] { (0, 0), (0, 2), (1, 0), (1, 1), (1, 2) },
                "D" => new[] { (0, 0), (0, 1), (0, 2), (1, 0), (1, 2) },
                "R" => new[] { (0, 0), (0, 1), (1, 0), (2, 0), (2, 1) },
                "L" => new[] { (0, 0), (0, 1), (1, 1), (2, 0), (2, 1) },
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }

        if (isReidBoat)
        {
            // The Reid Boat is a five-cell T: a three-cell bar and a centered two-cell stem.
            return direction switch
            {
                "U" => new[] { (0, 0), (0, 1), (0, 2), (1, 1), (2, 1) },
                "D" => new[] { (0, 1), (1, 1), (2, 0), (2, 1), (2, 2) },
                "L" => new[] { (0, 2), (1, 0), (1, 1), (1, 2), (2, 2) },
                "R" => new[] { (0, 0), (1, 0), (1, 1), (1, 2), (2, 0) },
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }

        var offsets = new (int row, int col)[length];
        for (int i = 0; i < length; i++)
            offsets[i] = direction == "V" ? (i, 0) : (0, i);
        return offsets;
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
