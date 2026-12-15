namespace Game.Battle.Inventory.Progress;

public class InventoryProgressUseFromInventoryUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public InventoryProgressUseFromInventoryUpdater(INow now, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

	private void UpdateProgress(PlayerEntityModel player) { }

	private void UpdateSource(PlayerEntityModel player) { }

	private void UpdateTarget(PlayerEntityModel player) { }

}

