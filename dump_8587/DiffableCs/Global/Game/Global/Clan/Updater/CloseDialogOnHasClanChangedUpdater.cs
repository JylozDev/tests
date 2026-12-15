namespace Game.Global.Clan.Updater;

public class CloseDialogOnHasClanChangedUpdater : IUpdater
{
	private readonly IScreenModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly bool _hasClan; //Field offset: 0x20

	public CloseDialogOnHasClanChangedUpdater(IScreenModel dialogModel, ClanModel clanModel) { }

	public override void Update() { }

}

