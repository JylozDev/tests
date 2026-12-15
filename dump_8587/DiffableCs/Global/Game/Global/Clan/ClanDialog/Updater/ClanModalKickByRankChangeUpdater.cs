namespace Game.Global.Clan.ClanDialog.Updater;

internal class ClanModalKickByRankChangeUpdater : IUpdater
{
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly long _publicId; //Field offset: 0x38
	private bool _isTriggered; //Field offset: 0x40

	public ClanModalKickByRankChangeUpdater(GeneralContextActionRules contextActionRules, ModalDialogModel modalDialogModel, PersonalNotificationModel personalNotificationModel, ClanLocalization clanLocalization, GlobalUISoundModel uiSoundModel, long publicId) { }

	public override void Update() { }

}

