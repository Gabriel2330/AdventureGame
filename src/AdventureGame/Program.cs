namespace AdventureGame;

public class Program
{
	public static void Main()
	{
		Room entrance = new Room("Entrance", "The entrance to the adventure.");
		Room hallway = new Room("Hallway", "A dark and mysterious hallway.");
		Room archive = new Room("Archive", "A room filled with ancient books.");

		Console.WriteLine($"{entrance.Name}: {entrance.Description}");
		Console.WriteLine($"{hallway.Name}: {hallway.Description}");
		Console.WriteLine($"{archive.Name}: {archive.Description}");
	}
}