namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsIsCreatingUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanSettingsDialogView _view; //Field offset: 0x18
	private bool _isClanCreating; //Field offset: 0x20

	public ClanSettingsIsCreatingUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView view) { }

	public override void Update() { }

}

