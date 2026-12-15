namespace Game.Battle.Markers.Sound.Updaters;

public class BreakableColliderSoundMarkerUpdater : IStoppedUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly BreakableColliderModel _breakableColliderModel; //Field offset: 0x18
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x20
	private readonly MarkerViewDescription _markerDescription; //Field offset: 0x28
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x30
	private readonly BreakableColliderView _view; //Field offset: 0x38
	private SoundMarkerModel _markerModel; //Field offset: 0x40
	private bool _isBroken; //Field offset: 0x48

	public BreakableColliderSoundMarkerUpdater(BattleCameraModel cameraModel, BreakableColliderModel breakableColliderModel, SoundMarkersModel soundMarkersModel, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BreakableColliderView view, IRegisterDisposable registerDisposable) { }

	private void CreateMarker() { }

	private void RemoveMarker() { }

	public override void Stop() { }

	public override void Update() { }

}

