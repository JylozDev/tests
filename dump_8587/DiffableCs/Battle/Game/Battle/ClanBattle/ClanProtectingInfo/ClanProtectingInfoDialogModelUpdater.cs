namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectingInfoDialogModelUpdater : IUpdater
{
	private readonly ClanProtectingInfoDialogModel _model; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly ClanModel _clanModel; //Field offset: 0x20
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x28
	private readonly ClanBattleBetModel _clanBattleBetModel; //Field offset: 0x30
	private readonly ClanBattleAuctionPeriodConfig _auctionPeriodConfig; //Field offset: 0x38

	public ClanProtectingInfoDialogModelUpdater(ClanProtectingInfoDialogModel model, IRealmInfoSourceModel realmInfoSourceModel, INow now, ClanModel clanModel) { }

	public override void Update() { }

}

