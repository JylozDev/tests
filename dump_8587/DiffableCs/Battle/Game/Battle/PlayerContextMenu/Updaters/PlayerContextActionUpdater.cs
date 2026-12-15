namespace Game.Battle.PlayerContextMenu.Updaters;

internal class PlayerContextActionUpdater : IUpdater
{
	private readonly PlayerContextMenuView _playerContextMenuView; //Field offset: 0x10
	private readonly PlayerContextMenuActions _playerContextMenuActions; //Field offset: 0x18
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x20

	public PlayerContextActionUpdater(PlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel) { }

	public override void Update() { }

}

