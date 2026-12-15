namespace Game.Global.Clan.ClanDialog;

public class ClanContextMenuButtonsUpdater : IUpdater
{
	private readonly RealmBattleStateModel _battleStateModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly ClanModel _clanModel; //Field offset: 0x20
	private readonly PartyModel _partyModel; //Field offset: 0x28
	private readonly ClanParticipantContextMenuView _view; //Field offset: 0x30
	private readonly BlackListModel _blackListModel; //Field offset: 0x38

	public ClanContextMenuButtonsUpdater(RealmBattleStateModel battleStateModel, ClanDialogModel dialogModel, ClanModel clanModel, PartyModel partyModel, ClanParticipantContextMenuView view, BlackListModel blackListModel) { }

	private bool GetCanInviteToParty() { }

	public override void Update() { }

}

