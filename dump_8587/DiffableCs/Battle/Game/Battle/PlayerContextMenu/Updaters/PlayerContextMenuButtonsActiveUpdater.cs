namespace Game.Battle.PlayerContextMenu.Updaters;

public class PlayerContextMenuButtonsActiveUpdater : IUpdater
{
	private readonly PlayerContextMenuView _dialogView; //Field offset: 0x10
	private readonly Func<ContextMenuButtonType, Boolean> _getIsActive; //Field offset: 0x18

	public PlayerContextMenuButtonsActiveUpdater(PlayerContextMenuView dialogView, Func<ContextMenuButtonType, Boolean> getIsActive) { }

	public override void Update() { }

}

