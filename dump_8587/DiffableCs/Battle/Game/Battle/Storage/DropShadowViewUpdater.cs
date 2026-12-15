namespace Game.Battle.Storage;

public class DropShadowViewUpdater : UpdaterPoolItem, IUpdater
{
	private DragShadowView _dragShadowView; //Field offset: 0x20
	private InventoryShadowAreaModel _inventoryShadowAreaModel; //Field offset: 0x28
	private float _cellSize; //Field offset: 0x30
	private Vector2 _cellPadding; //Field offset: 0x34
	private UseItemDragAndDropModel _useItemDragAndDropViewModel; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48
	private Vector2 _size; //Field offset: 0x4C
	private bool _isValid; //Field offset: 0x54
	private Vector2 _position; //Field offset: 0x58

	public DropShadowViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public DropShadowViewUpdater Init(DragShadowView dragShadowView, InventoryShadowAreaModel inventoryShadowAreaModel, float cellSize, Vector2 cellPadding, UseItemDragAndDropModel useItemDragAndDropViewModel) { }

	protected virtual void OnUpdate() { }

}

