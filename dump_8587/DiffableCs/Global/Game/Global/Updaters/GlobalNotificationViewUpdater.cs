namespace Game.Global.Updaters;

public class GlobalNotificationViewUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly GlobalNotificationView _notificationView; //Field offset: 0x20
	private readonly ClanShowdownNotificationView _showdownNotificationView; //Field offset: 0x28
	private readonly AppointmentNotificationView _appointmentResultGlobalNotification; //Field offset: 0x30
	private readonly TaxPointGlobalNotificationView _taxPointGlobalNotification; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private readonly TaxPointGlobalNotificationView _conquestTaxPointGlobalNotification; //Field offset: 0x48
	private readonly ConfiscationNotificationView _confiscationNotificationView; //Field offset: 0x50
	private readonly PlotAlarmNotificationView _plotAlarmNotificationView; //Field offset: 0x58
	private readonly WinnerNumberNotificationView _winnerNumberNotificationView; //Field offset: 0x60
	private readonly WinnersNotificationView _winnersNotificationView; //Field offset: 0x68
	private readonly EvictedAlarmNotificationView _evictedAlarmNotificationView; //Field offset: 0x70
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x78
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x80
	private readonly ClanModel _clanModel; //Field offset: 0x88
	private readonly GlobalLocalizationKeys _localization; //Field offset: 0x90
	private readonly INow _now; //Field offset: 0x98
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0xA0
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0xA8
	private readonly GameSettingsModel _gameSettings; //Field offset: 0xB0

	public GlobalNotificationViewUpdater(GlobalModel globalModel, GlobalNotificationView notificationView, ClanShowdownNotificationView showdownNotificationView, AppointmentNotificationView appointmentResultGlobalNotification, TaxPointGlobalNotificationView taxPointGlobalNotification, TaxPointGlobalNotificationView conquestTaxPointGlobalNotification, ConfiscationNotificationView confiscationNotificationView, PlotAlarmNotificationView plotAlarmNotificationView, WinnerNumberNotificationView winnerNumberNotificationView, WinnersNotificationView winnersNotificationView, EvictedAlarmNotificationView evictedAlarmNotificationView, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

