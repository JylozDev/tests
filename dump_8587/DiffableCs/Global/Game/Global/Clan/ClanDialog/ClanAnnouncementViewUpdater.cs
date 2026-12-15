namespace Game.Global.Clan.ClanDialog;

public class ClanAnnouncementViewUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly ClanAnnouncementView _view; //Field offset: 0x28
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x30
	private bool _isAnnouncementEdit; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40

	public ClanAnnouncementViewUpdater(GlobalModel globalModel, ClanAnnouncementView view, ClanDialogModel dialogModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

	private void UpdateAnnouncement() { }

}

