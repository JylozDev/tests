namespace Game.Battle.ClanBattle;

public class ClanBattleModeUpdater : IUpdater
{
	private readonly ClanBattleUpdater _zoneUpdater; //Field offset: 0x10
	private readonly IUpdater _updaters; //Field offset: 0x18

	public ClanBattleModeUpdater(ClanBattleModel clanBattleModel, ClanBattleTeamZonesModel clanBattleTeamZonesModel, LocationDescription location, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, GlobalModel globalModel, BattleModel battleModel, ITopBattleUIView topBattleUIView, GameObject mainEventObject) { }

	public override void Update() { }

}

