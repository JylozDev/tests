namespace Game.Global.RegionUserNotification;

public class RegionUserNotificationUpdater : IUpdater
{
	private readonly RegionUserNotificationModel _regionUserNotificationModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x20
	private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel; //Field offset: 0x28
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly RegionUserNotificationsLocalization _regionUserNotificationsLocalization; //Field offset: 0x40
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel; //Field offset: 0x50

	public RegionUserNotificationUpdater(GlobalModel globalModel, INow now, RegionUserNotificationsLocalization regionUserNotificationsLocalization, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

