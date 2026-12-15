namespace Game.Battle;

public class BattleDataCacheUpdater : IUpdater
{
	private readonly IClientUpdater _characterSlotsUpdater; //Field offset: 0x10
	private readonly IUpdater _clanBattleTeamCacheUpdater; //Field offset: 0x18
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x20

	public BattleDataCacheUpdater(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

