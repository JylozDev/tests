namespace Game.Battle.Inventory;

public class BlockedSlotsUpdater : IUpdater
{
	private readonly BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18

	public BlockedSlotsUpdater(BlockedSlotsModel blockedSlotsModel, TimeModel timeModel) { }

	public override void Update() { }

}

