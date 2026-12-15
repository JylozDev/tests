namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsPageArrowUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly CompositeButtonView _pageButton; //Field offset: 0x18
	private readonly int _inactivePage; //Field offset: 0x20
	private bool _wasInteractable; //Field offset: 0x24

	public ClanSettingsPageArrowUpdater(ClanSettingsDialogModel dialogModel, CompositeButtonView pageButton, int inactivePage) { }

	public override void Update() { }

}

