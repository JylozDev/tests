namespace Game.Global.UI.ContextMenu;

public class ContextMenuOnTapMissUpdater : IUpdater
{
	private readonly InputActions _inputActions; //Field offset: 0x10
	private readonly ContextMenuView _contextMenuView; //Field offset: 0x18
	private readonly Action _onTapMiss; //Field offset: 0x20

	public ContextMenuOnTapMissUpdater(InputActions inputActions, ContextMenuView contextMenuView, Action onTapMiss) { }

	public override void Update() { }

}

