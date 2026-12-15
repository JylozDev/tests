namespace Game.Battle.Inventory.RestrictedCells;

public class SectorCenterRestrictedCellsViewUpdater : UpdaterPoolItem, IUpdater
{
	private BattleCharacterModel _player; //Field offset: 0x20
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x28
	private SectorDescription _sectorDescription; //Field offset: 0x30
	private InventoryDropMessageView _view; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40

	public SectorCenterRestrictedCellsViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SectorCenterRestrictedCellsViewUpdater Init(BattleCharacterModel player, InventoryDragAndDropModel dragModel, SectorDescription sector, InventoryDropMessageView view) { }

	protected virtual void OnUpdate() { }

}

