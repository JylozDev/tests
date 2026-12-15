namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsCloseOnRankChangedUpdater : IUpdater
{
	private readonly ClanDialogModel _clanDialogModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private bool _isTriggered; //Field offset: 0x40

	public ClanSettingsCloseOnRankChangedUpdater(GlobalModel globalModel, ClanSettingsDialogModel dialogModel, ClanModel clanModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

