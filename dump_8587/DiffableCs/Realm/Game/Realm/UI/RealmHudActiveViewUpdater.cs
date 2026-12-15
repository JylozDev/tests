namespace Game.Realm.UI;

public class RealmHudActiveViewUpdater : IUpdater
{
	private readonly RealmHudActiveView _view; //Field offset: 0x10
	private readonly TopRealmHudActiveView _topView; //Field offset: 0x18
	private readonly ClanModel _clanModel; //Field offset: 0x20
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly ScreenOpenChecker _screensToHideHudChecker; //Field offset: 0x38
	private readonly ScreenOpenChecker _screensToHideNotificationChecker; //Field offset: 0x40

	public RealmHudActiveViewUpdater(GlobalModel globalModel, RealmHudActiveView view, TopRealmHudActiveView topView) { }

	public override void Update() { }

}

