namespace Game.Global.Notification;

public class LocationConnectionLimitNotifier
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly Text<TimeSpan> _limitText; //Field offset: 0x30

	public LocationConnectionLimitNotifier(GlobalModel globalModel, PopupNotificationKeys popupNotificationKeys) { }

	private bool TryGetConnectionResource(BattleModeDescription battleMode, out ExpiringResourceModel connection) { }

	public bool TryNotify(BattleModeDescription battleMode) { }

}

