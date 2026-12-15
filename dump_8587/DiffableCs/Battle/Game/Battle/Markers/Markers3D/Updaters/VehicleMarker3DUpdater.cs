namespace Game.Battle.Markers.Markers3D.Updaters;

public class VehicleMarker3DUpdater : Marker3DUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Marker3DVehicleModel _model; //Field offset: 0x20
	private readonly Marker3DViewDescription _viewDescription; //Field offset: 0x28
	private readonly ColorPartyViewDescription _colorPartyViewDescription; //Field offset: 0x30
	private readonly VehicleMarker3DView _view; //Field offset: 0x38
	private Color _color; //Field offset: 0x40

	public VehicleMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DVehicleModel model, VehicleMarker3DView view, BattleScreenContent screenContent) { }

	protected virtual void UpdateData() { }

	protected virtual void UpdateVisibility(out bool isActuallyVisible) { }

}

