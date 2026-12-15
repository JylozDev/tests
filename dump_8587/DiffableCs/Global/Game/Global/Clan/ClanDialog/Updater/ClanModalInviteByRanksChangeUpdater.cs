namespace Game.Global.Clan.ClanDialog.Updater;

internal class ClanModalInviteByRanksChangeUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private bool _isTriggered; //Field offset: 0x38

	public ClanModalInviteByRanksChangeUpdater(GlobalModel globalModel, ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

