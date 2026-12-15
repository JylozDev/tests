namespace Game.Battle.EntityModel.Building;

public class CameraDetectUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private const float _exp = 0,001; //Field offset: 0x0
	private const long _cameraAttentionDuration = 3000; //Field offset: 0x0
	private LocationCameraDescription _cameraDescription; //Field offset: 0x20
	private CameraModel _cameraModel; //Field offset: 0x28
	private MarkersModel _markersModel; //Field offset: 0x30
	private CameraViewDescriptions _cameraViewDescriptions; //Field offset: 0x38
	private CameraZoneTriggerModel _triggerModel; //Field offset: 0x40
	private INow _now; //Field offset: 0x48
	private SecurityAlarmModel _securityAlarmModel; //Field offset: 0x50
	private SpectatorMarkerModel _spectatorMarker; //Field offset: 0x58
	private bool _isVisible; //Field offset: 0x60
	private int _markerId; //Field offset: 0x64

	public CameraDetectUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CameraDetectUpdater Init(LocationCameraDescription cameraDescription, CameraModel cameraModel, SecurityAlarmModel securityAlarmModel, MarkersModel markersModel, CameraViewDescriptions cameraViewDescriptions, CameraZoneTriggerModel triggerModel, INow now) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

