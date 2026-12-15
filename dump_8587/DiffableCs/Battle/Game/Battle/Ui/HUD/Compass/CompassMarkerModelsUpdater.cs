namespace Game.Battle.Ui.HUD.Compass;

public class CompassMarkerModelsUpdater : IUpdater
{
	private const float _yawFullRound = 360; //Field offset: 0x0
	private readonly CompassMarkersModel _markersModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18

	public CompassMarkerModelsUpdater(CompassMarkersModel markersModel, BattleCameraModel cameraModel) { }

	public override void Update() { }

	private static float YawToNormalized(float markerYaw, float cameraYaw) { }

}

