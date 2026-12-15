namespace Game.Battle.Markers.Markers3D.Updaters;

public class CargoWorkbenchMarker3DUpdater : Marker3DUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Marker3DCargoWorkbenchModel _model; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Marker3DViewDescription _viewDescription; //Field offset: 0x30
	private readonly CargoWorkbenchMarker3DView _view; //Field offset: 0x38

	public CargoWorkbenchMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DCargoWorkbenchModel model, CargoWorkbenchMarker3DView view, INow now, BattleScreenContent screenContent) { }

	protected virtual void UpdateData() { }

	protected virtual void UpdateVisibility(out bool isActuallyVisible) { }

}

