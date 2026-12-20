using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class EncounterTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => EncounterCleared;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public bool EncounterCleared
    {
        get;
        private set
        {
            field = value;
            UpdateButtons();
        }
    } // TODO: Set this to true when Encounter won

    public EncounterTile(Direction direction) : base(direction)
    {
        Background = new ImageBrush(new BitmapImage(new Uri(@"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\Open.png")));
    }

    protected override void OnSpecial()
    {
        Console.WriteLine("TODO: Enter Encounter");
        EncounterCleared = true;
    }
}