namespace Game.Global.Clan.Updater;

public class ClanBattlePhaseGlobalNotificationsUpdater : IUpdater
{
	private const long _notificationBufferTime = 5000; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanBattleAuctionPeriodConfig _objectsPeriodConfig; //Field offset: 0x18
	private readonly ClanBattleAuctionPeriodConfig _sectorsPeriodConfig; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _content; //Field offset: 0x30
	private int _objPeriodIndex; //Field offset: 0x38
	private int _sectorPeriodIndex; //Field offset: 0x3C
	private long _objClanBattleStartTs; //Field offset: 0x40
	private long _sectorClanBattleStartTs; //Field offset: 0x48
	private bool _isInited; //Field offset: 0x50

	private long RegionTsOffset
	{
		private get { } //Length: 41
	}

	public ClanBattlePhaseGlobalNotificationsUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> content) { }

	private long get_RegionTsOffset() { }

	private void Init() { }

	public override void Update() { }

}

