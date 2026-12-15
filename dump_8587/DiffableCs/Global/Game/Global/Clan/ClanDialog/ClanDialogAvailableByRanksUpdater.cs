namespace Game.Global.Clan.ClanDialog;

public class ClanDialogAvailableByRanksUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogView _dialogView; //Field offset: 0x18
	private readonly TabData<ClanTabs> _clanTabs; //Field offset: 0x20

	public ClanDialogAvailableByRanksUpdater(ClanModel clanModel, ClanDialogView dialogView, TabData<ClanTabs> clanTabs) { }

	public override void Update() { }

}

