using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class ExitTile : Tile 
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => false;
    public override bool CanWalkLeft => false;

    public override bool CanEnter
    {
        get
        {
            Console.WriteLine("TODO: Ask if the user wants to proceed, there might not be a way back...");
            return true; // TODO: return false if the user doesn't want to proceed
        }
    }
    public override bool HasSpecial => false;

    public ExitTile() : base(Direction.North)
    {
        Background = new ImageBrush(new BitmapImage(new Uri(@"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\DeadEnd.png")));
    }

    protected override void OnEnter()
    {
        Console.WriteLine("TODO: Start Boss");
    }
}