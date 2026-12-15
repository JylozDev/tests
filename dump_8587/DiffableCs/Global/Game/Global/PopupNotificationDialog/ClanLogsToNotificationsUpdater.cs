namespace Game.Global.PopupNotificationDialog;

public class ClanLogsToNotificationsUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x18
	private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel; //Field offset: 0x20
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly SystemChatMessageSource _clanBattleChat; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private Byte[] _lastLogData; //Field offset: 0x48
	private long _lastNotificationTs; //Field offset: 0x50
	private bool _hasClan; //Field offset: 0x58

	public ClanLogsToNotificationsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, INow now) { }

	private void SetLastNotification() { }

	public override void Update() { }

}

