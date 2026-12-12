namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	private static string Capture(Action action, string input = "")
	{
		var previousIn = Console.In;
		var previousOut = Console.Out;
		using var reader = new StringReader(input);
		using var writer = new StringWriter();
		try
		{
			Console.SetIn(reader);
			Console.SetOut(writer);
			action();
			return writer.ToString();
		}
		finally
		{
			Console.SetIn(previousIn);
			Console.SetOut(previousOut);
		}
	}

	private static string Play(string commands) =>
		Capture(Program.Main, commands.Replace(",", Environment.NewLine));

	private static string[] Maps(string commands) =>
		Play(commands).Split("Dungeon map").Skip(1).Select(part => part.Split("@ you")[0]).ToArray();

	private const string ToArchive = "GO EAST,TAKE LAMP,USE LAMP,GO NORTH";
	private const string ToStorage = ToArchive + ",TAKE IRON KEY,GO SOUTH,OPEN IRON DOOR,GO EAST";

	[Fact]
	public void MixedCaseMap_TracksMovementAndHidesUnvisitedRooms()
	{
		var maps = Maps("mAp,GO EAST,MAP,GO WEST,MAP");
		Assert.Contains("[@ Entrance]", maps[0]);
		Assert.Contains("[?]", maps[0]);
		Assert.DoesNotContain("Gallery", maps[0]);
		Assert.Contains("[@ Gallery]", maps[1]);
		Assert.Contains("[Entrance]", maps[1]);
		Assert.Contains("[Gallery]", maps[2]);
		Assert.Contains("[@ Entrance]", maps[2]);
		Assert.DoesNotContain("Archive", maps[2]);
	}

	[Fact]
	public void BothDoors_ReflectOpeningAndBlockedMovement()
	{
		var maps = Maps(ToArchive + ",MAP,OPEN OAK DOOR,MAP,TAKE IRON KEY,GO SOUTH,GO EAST,MAP,OPEN IRON DOOR,MAP");
		Assert.Contains("--X--", maps[0]);
		Assert.DoesNotContain("--X--", maps[1]);
		Assert.Contains("--O--", maps[1]);
		Assert.Contains("[@ Gallery]", maps[2]);
		Assert.Contains("--L--", maps[2]);
		Assert.DoesNotContain("--L--", maps[3]);
		Assert.Equal(2, maps[3].Split("--O--").Length - 1);
	}

	[Fact]
	public void Lever_AddsNorthExitBeforeWorkshopIsExplored()
	{
		var maps = Maps(ToStorage + ",MAP,INTERACT LEVER,MAP,GO NORTH,GO SOUTH,MAP");
		Assert.Equal(1, maps[0].Count(c => c == '|'));
		Assert.Equal(2, maps[1].Count(c => c == '|'));
		Assert.DoesNotContain("Workshop", maps[1]);
		Assert.Contains("[Workshop]", maps[2]);
		Assert.Contains("[@ Storage]", maps[2]);
	}

	[Fact]
	public void DarkRetreat_DoesNotDiscoverArchiveOrItsDoor()
	{
		var map = Assert.Single(Maps("GO EAST,GO NORTH,MAP EXTRA,GO SOUTH,MAP"));
		Assert.DoesNotContain("Archive", map);
		Assert.DoesNotContain("--X--", map);
	}

	[Fact]
	public void Darkness_RejectsArgumentsThenInterruptsValidMap()
	{
		string output = Play("GO EAST,GO NORTH,MAP EXTRA,MAP,QUIT");
		Assert.Contains("MAP takes no arguments.", output);
		Assert.Contains("unfold your map", output);
		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("Dungeon map", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	[Fact]
	public void ReactivatedAndDroppedLamp_AllowMapping()
	{
		var maps = Maps("GO EAST,TAKE LAMP,GO NORTH,USE LAMP,MAP,DROP LAMP,MAP,GO SOUTH,MAP");
		Assert.Contains("[@ Archive]", maps[0]);
		Assert.Equal(maps[0], maps[1]);
		Assert.Contains("[Archive]", maps[2]);
		Assert.DoesNotContain("Brass Token", maps[0]);
	}

	[Fact]
	public void RepeatedMap_PreservesPlayerAndWorldReferences()
	{
		var start = new Room("Start", "");
		var end = new Room("End", "");
		start.Connect(Room.NORTH, end);
		var player = new Player(start);
		var item = new Item("Coin", "");
		start.PlaceItem(item);
		Assert.True(player.TryTake("Coin", out _));
		Assert.True(player.TryMove(Room.NORTH, out _));
		var known = new HashSet<Room> { start, end };
		ICommand command = new MapCommand(known);
		string first = Capture(() => command.Execute(player, ""));
		Assert.Equal(first, Capture(() => command.Execute(player, "")));
		Assert.Same(end, player.CurrentRoom);
		Assert.Equal(Room.SOUTH, player.ReturnDirection);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Same(item, Assert.Single(player.Inventory));
		Assert.Same(start, end.South);
		Assert.Same(end, start.North);
		Assert.Equal(2, known.Count);
	}

	[Fact]
	public void MapDuringAdventure_AllowsHealingAndVictory()
	{
		string output = Play(ToStorage + ",TAKE WEAPON,MAP,INTERACT LEVER,GO NORTH,GO EAST,MAP," +
			"TAKE POTION,USE POTION,USE WEAPON ON GOBLIN,GO EAST,MAP,TAKE CHEST KEY,OPEN TREASURE CHEST,MAP,TAKE TREASURE");
		Assert.Contains("[@ Workshop]", output);
		Assert.Contains("You are Healthy.", output);
		Assert.Contains("[@ Inner Hall]", output);
		Assert.Contains("You recovered the Treasure. Victory!", output);
	}
}
