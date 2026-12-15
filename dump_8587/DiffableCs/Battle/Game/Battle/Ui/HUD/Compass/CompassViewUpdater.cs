namespace Game.Battle.Ui.HUD.Compass;

public class CompassViewUpdater : IUpdater
{
	private readonly PooledLoadedComponentContent<CompassMarkerView> _signalMarkerContent; //Field offset: 0x10
	private readonly PooledLoadedComponentContent<CompassMarkerView> _teammateMarkerContent; //Field offset: 0x18
	private readonly IUpdater _updaters; //Field offset: 0x20

	public CompassViewUpdater(CompassMarkersModel markersModel, BattleCameraModel cameraModel, CompassView view, BattleScreenContent battleScreenContent, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

