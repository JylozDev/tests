namespace Game.Global.Party;

public class PostPartyEventsToPartyChatUpdater : IUpdater
{
	private struct PartyMember
	{
		public long PublicId; //Field offset: 0x0
		public string ClanTag; //Field offset: 0x8
		public string Nickname; //Field offset: 0x10

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x20
	private readonly SystemChatMessageSource _chatSource; //Field offset: 0x28
	private readonly PartyMember[] _oldMembers; //Field offset: 0x30
	private bool _wasInParty; //Field offset: 0x38

	public PostPartyEventsToPartyChatUpdater(PartyModel partyModel, GlobalScreenContent globalScreenContent, INow now) { }

	private void ResolveInParty(out bool isInParty) { }

	private void ResolvePartyRoster() { }

	public override void Update() { }

}

