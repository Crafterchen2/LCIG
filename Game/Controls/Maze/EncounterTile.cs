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
            UpdateButtonVisibilities();
        }
    } // TODO: Set this to true when Encounter won

    protected override void OnEnter()
    {
        Console.WriteLine("TODO: Enter Encounter");
    }
}