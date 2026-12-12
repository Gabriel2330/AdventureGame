using static AdventureGame.Room;

namespace AdventureGame;

public class MapCommand(IReadOnlySet<Room> discovered) : ICommand
{
	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		message = words.Length == 1 ? string.Empty : $"{Verb} takes no arguments.";
		return words.Length == 1;
	}

	public string DescribeInterruptedAttempt()
	{
		return "As you unfold your map in the dark, you hear claws on stone.";
	}

	public void Execute(Player player, string target)
	{
		if (!Program.HasLight(player))
		{
			Console.WriteLine("It is too dark to read the map.");
			return;
		}

		Console.WriteLine("Dungeon map   ^ NORTH");
		Draw(player.CurrentRoom);
		Console.WriteLine("@ you   ? unexplored   Doors: L locked, X closed, O open");
	}

	private static readonly (string Direction, int Dx, int Dy)[] Steps =
	{
		(NORTH, 0, -1), (SOUTH, 0, 1), (EAST, 1, 0), (WEST, -1, 0)
	};

	private void Draw(Room current)
	{
		// Each room occupies an even grid point. Odd points hold connections.
		Dictionary<(int X, int Y), string> cells = new();
		HashSet<Room> placed = new() { current };
		Queue<(Room Room, int X, int Y)> pending = new();
		pending.Enqueue((current, 0, 0));

		while (pending.Count > 0)
		{
			var (room, x, y) = pending.Dequeue();
			cells[(x, y)] = room == current ? $"[@ {room.Name}]" : $"[{room.Name}]";

			foreach (var (direction, dx, dy) in Steps)
			{
				Room? next = room.GetNeighbor(direction);
				if (next is null)
				{
					continue;
				}

				cells[(x + dx, y + dy)] = Connection(room.GetDoor(direction), dx == 0);
				if (!placed.Add(next))
				{
					continue;
				}

				int nextX = x + 2 * dx;
				int nextY = y + 2 * dy;
				if (discovered.Contains(next))
				{
					pending.Enqueue((next, nextX, nextY));
				}
				else
				{
					cells[(nextX, nextY)] = "[?]";
				}
			}
		}

		PrintGrid(cells);
	}

	private static string Connection(Door? door, bool vertical)
	{
		if (door is null)
		{
			return vertical ? "|" : "-----";
		}

		string symbol = door.IsOpen ? "O" : door.IsLocked ? "L" : "X";
		return vertical ? symbol : $"--{symbol}--";
	}

	private static void PrintGrid(Dictionary<(int X, int Y), string> cells)
	{
		int left = cells.Keys.Min(p => p.X);
		int right = cells.Keys.Max(p => p.X);
		int bottom = cells.Keys.Max(p => p.Y);
		int width = cells.Values.Max(value => value.Length);
		if (width % 2 == 0) width++;

		for (int y = cells.Keys.Min(p => p.Y); y <= bottom; y++)
		{
			string line = "";
			for (int x = left; x <= right; x++)
			{
				string value = cells.GetValueOrDefault((x, y), "");
				int size = x % 2 == 0 ? width : 5;
				int padding = (size - value.Length) / 2;
				bool room = value.StartsWith('[');
				char before = room && cells.ContainsKey((x - 1, y)) ? '-' : ' ';
				char after = room && cells.ContainsKey((x + 1, y)) ? '-' : ' ';
				line += (new string(before, padding) + value).PadRight(size, after);
			}
			Console.WriteLine(line.TrimEnd());
		}
	}
}
