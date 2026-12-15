namespace Game.Realm.Detail;

public class RealmDetailModelUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x18

	public RealmDetailModelUpdater(RealmModel realmModel, MapCameraSettingsViewDescription cameraSettings) { }

	public override void Update() { }

}

