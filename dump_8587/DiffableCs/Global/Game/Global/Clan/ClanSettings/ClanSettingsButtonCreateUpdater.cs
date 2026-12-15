namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsButtonCreateUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x20
	private readonly ClanSettingsDialogView _dialogView; //Field offset: 0x28
	private readonly Text<Money, String> _createText; //Field offset: 0x30
	private bool _enoughMoney; //Field offset: 0x38
	private bool _isInteractable; //Field offset: 0x39

	public ClanSettingsButtonCreateUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, ICoinsReadonlyModel coinsModel, ClanSettingsDialogView dialogView, ClanLocalization clanLocalization) { }

	private string GetCreateClanConfirmationButtonColorCode(bool isEnough) { }

	public override void Update() { }

}

