namespace Game.Battle.Party;

public class BattlePartyUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly BattlePartyData _battlePartyData; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20

	public BattlePartyUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerPartyData playerPartyData, IRoomConnections roomConnections, PartyLocalization partyLocalization, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

