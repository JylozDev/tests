namespace Game.Global.Party.Dialog;

public class PartyPlayerLineUpdater : IUpdater
{
	private enum Status : int
	{
		InParty = 0,
		Invited = 1,
		Empty = 2,
		InPartyOtherLayer = 3,
	}

	private readonly int _index; //Field offset: 0x10
	private readonly PartyPlayerLineView _partyPlayerLineView; //Field offset: 0x18
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x20
	private readonly PartyModel _partyModel; //Field offset: 0x28
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x30
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x38
	private Status _lastStatus; //Field offset: 0x40
	private PartyMemberCheckStatus _checkStatus; //Field offset: 0x44
	private NicknameState _nicknameState; //Field offset: 0x48

	public PartyPlayerLineUpdater(int index, PartyPlayerLineView partyPlayerLineView, PartyManagerDialogModel partyManagerDialogModel, GlobalModel globalModel) { }

	private Status GetState() { }

	private PartyMemberCheckStatus GetStateInParty(PartyMemberModel partyMemberModel, bool isThisPlayerLine) { }

	private void SetNicknameState(NicknameState nicknameState) { }

	private void SetStatusState(PartyMemberCheckStatus checkStatus) { }

	public override void Update() { }

	private void UpdateInPartyState(PartyMemberCheckStatus status) { }

	private void UpdateLeadership(bool isLead) { }

	private void UpdateLeaveButtonView() { }

	private void UpdateNickname(string clanTag, string nickname) { }

}

