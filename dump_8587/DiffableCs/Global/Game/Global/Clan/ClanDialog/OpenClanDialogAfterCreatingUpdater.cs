namespace Game.Global.Clan.ClanDialog;

public class OpenClanDialogAfterCreatingUpdater : IUpdater
{
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18

	public OpenClanDialogAfterCreatingUpdater(ClanDialogModel dialogModel, ClanModel clanModel) { }

	public override void Update() { }

}

