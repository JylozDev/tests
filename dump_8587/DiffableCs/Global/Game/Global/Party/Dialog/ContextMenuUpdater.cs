namespace Game.Global.Party.Dialog;

public class ContextMenuUpdater : IUpdater
{
	private readonly PartyManagerDialogView _dialogView; //Field offset: 0x10
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x28
	private readonly BlackListModel _blackListModel; //Field offset: 0x30
	private int _lastCallerIndex; //Field offset: 0x38

	public ContextMenuUpdater(PartyManagerDialogView dialogView, PartyManagerDialogModel partyManagerDialogModel, PartyModel partyModel, RealmBattleStateModel realmBattleStateModel, BlackListModel blackListModel) { }

	public override void Update() { }

	private void UpdateButtonsView() { }

}

