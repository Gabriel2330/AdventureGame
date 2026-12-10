namespace AdventureGame;

public class DropCommand : ICommand
{
	public string Verb => ICommand.DROP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length >= 2)
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} followed by an item name.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		player.TryDrop(target, out string message);
		Console.WriteLine(message);
	}

	public string DescribeInterruptedAttempt()
	{
		return "You reach for one of your belongings, but a growl from the darkness makes you freeze.";
	}
}
