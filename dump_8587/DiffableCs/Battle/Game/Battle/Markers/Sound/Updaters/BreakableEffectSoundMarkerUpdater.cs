namespace Game.Battle.Markers.Sound.Updaters;

public class BreakableEffectSoundMarkerUpdater : IUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x18
	private readonly MarkerViewDescription _markerDescription; //Field offset: 0x20
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x28
	private readonly BreakableEffectData _effectData; //Field offset: 0x30
	private readonly BreakableColliderView _view; //Field offset: 0x38
	private SoundMarkerModel _soundMarkerModel; //Field offset: 0x40
	private bool _wasHit; //Field offset: 0x48

	public BreakableEffectSoundMarkerUpdater(BattleCameraModel cameraModel, SoundMarkersModel soundMarkersModel, BreakableEffectData effectData, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BreakableColliderView view, IRegisterDisposable registerDisposable) { }

	private void CreateMarker() { }

	private void RemoveMarker() { }

	public override void Update() { }

}

