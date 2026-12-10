using AdventureGame;
using Xunit;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class UnitTest1
{
    [Fact]
    public void RoomStoresNameAndDescription()
    {
        Room room = new Room("Entrance", "Starting room");

        Assert.Equal("Entrance", room.Name);
        Assert.Equal("Starting room", room.Description);
    }

    [Fact]
    public void RoomsConnectInBothDirections()
    {
        Room entrance = new Room("Entrance", "Start");
        Room gallery = new Room("Gallery", "Hall");

        entrance.Connect(EAST, gallery);

        Assert.Same(gallery, entrance.East);
        Assert.Same(entrance, gallery.West);
    }

    [Fact]
    public void PlayerStartsInCorrectRoom()
    {
        Room entrance = new Room("Entrance", "Start");
        Player player = new Player(entrance);

        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void PlayerCanMoveToConnectedRoom()
    {
        Room entrance = new Room("Entrance", "Start");
        Room gallery = new Room("Gallery", "Hall");

        entrance.Connect(EAST, gallery);

        Player player = new Player(entrance);

        Assert.True(player.TryMove(EAST, out _));
        Assert.Same(gallery, player.CurrentRoom);
    }

    [Fact]
    public void PlayerCannotMoveWithoutExit()
    {
        Room entrance = new Room("Entrance", "Start");
        Player player = new Player(entrance);

        Assert.False(player.TryMove(NORTH, out _));
        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void PlayerCannotMoveInInvalidDirection()
    {
        Room entrance = new Room("Entrance", "Start");
        Player player = new Player(entrance);

        Assert.False(player.TryMove("UP", out _));
        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void InputIsNormalized()
    {
        Assert.Equal("GO EAST", Program.NormalizeInput(" go east "));
    }

    [Fact]
    public void NullInputReturnsQuit()
    {
        Assert.Equal("QUIT", Program.NormalizeInput(null));
    }
}