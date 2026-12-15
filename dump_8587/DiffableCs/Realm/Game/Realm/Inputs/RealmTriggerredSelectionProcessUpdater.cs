namespace Game.Realm.Inputs;

public class RealmTriggerredSelectionProcessUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmGridView _gridView; //Field offset: 0x18
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x20
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x28
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x30

	public RealmTriggerredSelectionProcessUpdater(RealmModel realmModel, RealmGridView gridView, MapCameraSettingsViewDescription cameraSettings, GameSettingsModel gameSettings, StreamerModeModel streamerModeModel) { }

	public override void Update() { }

}

