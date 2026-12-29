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

    public EncounterTile(Direction direction) : base(direction, Assets.Maze.Encounter.Tile)
    {
        
    }

    protected override void OnSpecial()
    {
        Console.WriteLine("TODO: Enter Encounter");
        EncounterCleared = true; // TODO: Set true only if encounter won
    }
}