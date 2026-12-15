namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsSaveButtonUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly ClanSettingsDialogView _dialogView; //Field offset: 0x20
	private bool _needSave; //Field offset: 0x28

	public ClanSettingsSaveButtonUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, ClanSettingsDialogView dialogView, ClanLocalization clanLocalization) { }

	private bool GetNeedSave() { }

	public override void Update() { }

}

