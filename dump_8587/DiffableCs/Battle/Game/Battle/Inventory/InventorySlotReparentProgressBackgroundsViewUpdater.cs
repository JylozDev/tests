namespace Game.Battle.Inventory;

public class InventorySlotReparentProgressBackgroundsViewUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryProgressItemModel _inventoryProgressItemModel; //Field offset: 0x20
	private IItemMoveContext _itemMoveContext; //Field offset: 0x28
	private InventoryProgressView _progressView; //Field offset: 0x30
	private RectTransform _progressParent; //Field offset: 0x38
	private Transform _parentView; //Field offset: 0x40
	private RectTransform _rectTransform; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x50

	public InventorySlotReparentProgressBackgroundsViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotReparentProgressBackgroundsViewUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, InventoryProgressView progressView, RectTransform progressParent, PointerButtonView pointerButtonView, Transform parentView) { }

	protected virtual void OnUpdate() { }

	private void ReleaseProgressBg() { }

}

