namespace Game.Global.PopupNotificationDialog;

public class ClanAppointmentNotificationUpdater : IUpdater
{
	private const long _timeGapToShowNotification = 3000; //Field offset: 0x0
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x18
	private readonly ClanBattleAppointmentNotificationsModel _clanBattleAppointmentNotificationsModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x30

	public ClanAppointmentNotificationUpdater(GlobalModel globalModel, INow now) { }

	public override void Update() { }

}

