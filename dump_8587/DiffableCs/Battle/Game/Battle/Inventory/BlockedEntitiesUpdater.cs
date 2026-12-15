namespace Game.Battle.Inventory;

public class BlockedEntitiesUpdater : IUpdater
{
	private readonly BlockedEntitiesModel _blockedEntitesModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18

	public BlockedEntitiesUpdater(BlockedEntitiesModel blockedEntitesModel, TimeModel timeModel) { }

	public override void Update() { }

}

