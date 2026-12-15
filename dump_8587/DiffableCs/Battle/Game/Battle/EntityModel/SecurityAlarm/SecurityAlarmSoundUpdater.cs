namespace Game.Battle.EntityModel.SecurityAlarm;

public class SecurityAlarmSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private SecurityAlarmModel _securityAlarm; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private BuildingEntityModel _buildingEntityModel; //Field offset: 0x38
	private bool _countDownStarted; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x41
	private RegisterDisposable _soundRegisterDisposable; //Field offset: 0x48

	public SecurityAlarmSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public SecurityAlarmSoundUpdater Init(SecurityAlarmModel securityAlarmModel, SoundEmitter soundEmitter, LocationScreenViewModel locationScreenViewModel, BuildingEntityModel buildingEntityModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void StopSound() { }

}

