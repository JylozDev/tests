namespace Game.Battle;

public class BattleCloseScreenOnHideUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x20
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private BattleCharacterState _state; //Field offset: 0x30

	public BattleCloseScreenOnHideUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleCloseScreenOnHideUpdater Init(InventoryDialogModel inventoryDialogModel, IBattleEntitiesModel battleEntitiesModel) { }

	protected virtual void OnUpdate() { }

}

