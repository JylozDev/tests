namespace Game.Battle.Inventory.RestrictedCells;

public abstract class RestrictedCellsModelUpdater : UpdaterPoolItem, IUpdater
{
	private BattleCharacterModel _battleCharacterModel; //Field offset: 0x20
	private RestrictedCellsModel _restrictedCellsModel; //Field offset: 0x28

	protected RestrictedCellsModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	protected abstract bool GetIsActive(IInventoryItemModel itemModel) { }

	protected void InitBase(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel) { }

	protected virtual void OnUpdate() { }

}

