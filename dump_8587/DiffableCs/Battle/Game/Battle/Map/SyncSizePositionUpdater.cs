namespace Game.Battle.Map;

internal class SyncSizePositionUpdater : IUpdater
{
	private readonly MapDialogView _dialogView; //Field offset: 0x10
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x18
	private readonly MapSizeModel _mapSizeModel; //Field offset: 0x20
	private readonly MapPosition _centerPosition; //Field offset: 0x28

	public SyncSizePositionUpdater(MapDialogView dialogView, MapConfigModel mapConfigModel, MapSizeModel mapSizeModel) { }

	private Vector2 GetCenterPosition() { }

	public override void Update() { }

}

