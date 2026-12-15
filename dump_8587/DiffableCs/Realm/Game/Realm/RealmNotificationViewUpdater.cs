namespace Game.Realm;

public class RealmNotificationViewUpdater : IUpdater
{
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x10
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x18
	private readonly TopRealmUiView _topRealmUiView; //Field offset: 0x20

	public RealmNotificationViewUpdater(GlobalUISoundModel soundModel, GlobalNotificationModel globalNotificationModel, TopRealmUiView topRealmUiView) { }

	public override void Update() { }

}

