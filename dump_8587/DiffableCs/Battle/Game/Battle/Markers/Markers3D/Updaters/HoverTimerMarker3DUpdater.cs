namespace Game.Battle.Markers.Markers3D.Updaters;

public class HoverTimerMarker3DUpdater : Marker3DUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Marker3DHoverTimerModel _model; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Marker3DViewDescription _viewDescription; //Field offset: 0x30
	private readonly TimerMarker3DView _view; //Field offset: 0x38

	public HoverTimerMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DHoverTimerModel model, TimerMarker3DView view, INow now, BattleScreenContent screenContent) { }

	protected virtual void UpdateData() { }

	protected virtual void UpdateVisibility(out bool isActuallyVisible) { }

}

