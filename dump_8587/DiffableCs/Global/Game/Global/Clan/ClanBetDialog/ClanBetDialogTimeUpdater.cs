namespace Game.Global.Clan.ClanBetDialog;

public class ClanBetDialogTimeUpdater : IUpdater
{
	private const long _criticalTime = 3600000; //Field offset: 0x0
	private readonly ModalCountdownModel _modalCountdownModel; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18
	private readonly Text<String> _text; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly ClanBattleBetModel _clanBattleBetModel; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly ProtectionContext _protectionContext; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig; //Field offset: 0x50
	private int _lastPeriodIndex; //Field offset: 0x58
	private int _lastStartOffsetIndex; //Field offset: 0x5C
	private bool _isCriticalTimeLeft; //Field offset: 0x60

	public ClanBetDialogTimeUpdater(ModalCountdownModel modalCountdownModel, ModalDialogModel modalDialogModel, Text<String> text, ClanModel clanModel, ClanBattleBetModel clanBattleBetModel, RealmInfoModel realmInfoModel, ProtectionContext protectionContext, INow now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig) { }

	private int GetStartOffsetIndex() { }

	public override void Update() { }

}

