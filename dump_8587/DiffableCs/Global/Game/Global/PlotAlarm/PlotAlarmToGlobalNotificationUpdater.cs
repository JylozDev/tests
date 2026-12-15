namespace Game.Global.PlotAlarm;

public class PlotAlarmToGlobalNotificationUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x18
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x20
	private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel; //Field offset: 0x28
	private readonly SystemChatMessageSource _chat; //Field offset: 0x30
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x38
	private readonly SectorsViewDescription _conquestSectorViewDescriptions; //Field offset: 0x40
	private readonly ClanModel _clanModel; //Field offset: 0x48
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x50
	private readonly string _hiddenInfoLabel; //Field offset: 0x58

	public PlotAlarmToGlobalNotificationUpdater(GlobalModel globalModel, INow now, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

