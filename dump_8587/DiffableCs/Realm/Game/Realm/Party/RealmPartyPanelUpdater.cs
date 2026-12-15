namespace Game.Realm.Party;

public class RealmPartyPanelUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly PartyMemberPanelsView _view; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28

	public RealmPartyPanelUpdater(PartyModel partyModel, PartyMemberPanelsView view, GlobalModel globalModel, INow now, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

