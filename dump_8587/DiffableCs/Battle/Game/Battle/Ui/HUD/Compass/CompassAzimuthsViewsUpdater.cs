namespace Game.Battle.Ui.HUD.Compass;

public class CompassAzimuthsViewsUpdater : IUpdater
{
	private const float _yawFullRound = 360; //Field offset: 0x0
	private const float _azimuthYawOffset = 180; //Field offset: 0x0
	private readonly CompassView _compassView; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18

	public CompassAzimuthsViewsUpdater(CompassView compassView, BattleCameraModel cameraModel) { }

	public override void Update() { }

	private static float YawToNormalized(float markerYaw, float cameraYaw) { }

}

