namespace Game.Battle.Inventory.RestrictedCells;

public class ExternalRestrictedItemViewUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDropMessageView _messageView; //Field offset: 0x20
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x28
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x30
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x38
	private BattleCharacterModel _battleCharacterModel; //Field offset: 0x40
	private Nullable<Boolean> _isMessageActive; //Field offset: 0x48

	public ExternalRestrictedItemViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ExternalRestrictedItemViewUpdater Init(InventoryDropMessageView messageView, InventoryDragAndDropModel dragAndDropModel, WorldEntitiesModel worldEntitiesModel, CurrentInventoryModel currentInventoryModel, BattleCharacterModel battleCharacterModel) { }

	protected virtual void OnUpdate() { }

}

