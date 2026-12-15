namespace Game.Global.Clan.ClanDialog;

public class ClanDialogParticipantsCounterViewUpdater : IUpdater
{
	private readonly ClanDialogView _view; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private int _wasCount; //Field offset: 0x20

	public ClanDialogParticipantsCounterViewUpdater(ClanDialogView view, ClanModel clanModel) { }

	public override void Update() { }

}

