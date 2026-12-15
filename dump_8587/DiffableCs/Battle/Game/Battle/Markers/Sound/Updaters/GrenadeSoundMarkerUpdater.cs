namespace Game.Battle.Markers.Sound.Updaters;

public class GrenadeSoundMarkerUpdater : UpdaterPoolItem, IUpdater
{
	private SoundMarkersModel _soundMarkersModel; //Field offset: 0x20
	private GrenadeClientModel _grenadeClientModel; //Field offset: 0x28
	private GrenadeView _grenadeView; //Field offset: 0x30
	private SoundMarkerModel _soundMarkerModel; //Field offset: 0x38
	private SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x40
	private bool _isTriggered; //Field offset: 0x48

	public GrenadeSoundMarkerUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeSoundMarkerUpdater Init(SoundMarkersModel soundMarkersModel, GrenadeClientModel grenadeClientModel, GrenadeView grenadeView, SoundMarkerViewDescriptions soundMarkerViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

