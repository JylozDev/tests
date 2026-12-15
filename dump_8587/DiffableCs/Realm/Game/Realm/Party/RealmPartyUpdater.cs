namespace Game.Realm.Party;

public class RealmPartyUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public RealmPartyUpdater(GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PartyMemberPanelsView partyView) { }

	public override void Update() { }

}

