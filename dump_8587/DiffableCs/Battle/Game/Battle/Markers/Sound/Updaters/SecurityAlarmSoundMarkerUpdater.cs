namespace Game.Battle.Markers.Sound.Updaters;

public class SecurityAlarmSoundMarkerUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private SecurityAlarmModel _securityAlarmModel; //Field offset: 0x20
	private SoundMarkersModel _soundMarkersModel; //Field offset: 0x28
	private SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x30
	private SoundMarkerModel _soundMarkerModel; //Field offset: 0x38
	private bool _isAlarm; //Field offset: 0x40

	public SecurityAlarmSoundMarkerUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public SecurityAlarmSoundMarkerUpdater Init(SecurityAlarmModel securityAlarmModel, SoundMarkersModel soundMarkersModel, LocationScreenViewModel locationScreenViewModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateIsAlarm(bool isAlarm) { }

}

