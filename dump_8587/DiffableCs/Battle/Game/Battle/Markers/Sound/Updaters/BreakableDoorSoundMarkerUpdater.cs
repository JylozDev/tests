namespace Game.Battle.Markers.Sound.Updaters;

public class BreakableDoorSoundMarkerUpdater : IStoppedUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly DoorModel _doorModel; //Field offset: 0x18
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x20
	private readonly MarkerViewDescription _markerDescription; //Field offset: 0x28
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x30
	private readonly DoorEntityView _doorView; //Field offset: 0x38
	private SoundMarkerModel _soundMarkerModel; //Field offset: 0x40
	private int _brokenCollidersCount; //Field offset: 0x48

	public BreakableDoorSoundMarkerUpdater(BattleCameraModel cameraModel, DoorModel doorModel, SoundMarkersModel soundMarkersModel, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, DoorEntityView doorView, IRegisterDisposable registerDisposable) { }

	private void CreateMarker() { }

	private int GetBrokenCount() { }

	private void RemoveMarker() { }

	public override void Stop() { }

	public override void Update() { }

}

