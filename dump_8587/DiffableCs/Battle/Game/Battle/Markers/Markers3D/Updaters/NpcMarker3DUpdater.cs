namespace Game.Battle.Markers.Markers3D.Updaters;

public class NpcMarker3DUpdater : Marker3DUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Marker3DNpcModel _model; //Field offset: 0x20
	private readonly Marker3DViewDescription _viewDescription; //Field offset: 0x28
	private readonly IconMarker3DView _view; //Field offset: 0x30

	public NpcMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DNpcModel model, IconMarker3DView view, BattleScreenContent screenContent) { }

	protected virtual void UpdateData() { }

	protected virtual void UpdateVisibility(out bool isActuallyVisible) { }

}

