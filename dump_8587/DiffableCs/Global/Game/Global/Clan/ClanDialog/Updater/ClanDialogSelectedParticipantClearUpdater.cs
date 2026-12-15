namespace Game.Global.Clan.ClanDialog.Updater;

public class ClanDialogSelectedParticipantClearUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogModel _clanDialogModel; //Field offset: 0x18

	public ClanDialogSelectedParticipantClearUpdater(ClanModel clanModel, ClanDialogModel clanDialogModel) { }

	public override void Update() { }

}

