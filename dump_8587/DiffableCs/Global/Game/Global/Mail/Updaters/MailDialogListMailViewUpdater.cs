namespace Game.Global.Mail.Updaters;

public class MailDialogListMailViewUpdater : UpdaterPoolItem, IUpdater
{
	private MailModel _mail; //Field offset: 0x20
	private MailDialogModel _dialogModel; //Field offset: 0x28
	private MailDialogListItemView _view; //Field offset: 0x30
	private MailViewDescriptions _mailViewDescriptions; //Field offset: 0x38
	private RegionUserModel _regionUserModel; //Field offset: 0x40
	private INow _now; //Field offset: 0x48
	private MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x50
	private bool _hasExpirationTimer; //Field offset: 0x58
	private Nullable<Boolean> _isIndicatorActive; //Field offset: 0x59

	public MailDialogListMailViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MailDialogListMailViewUpdater Init(MailModel mail, MailDialogModel dialogModel, MailDialogListItemView view, MailViewDescriptions mailViewDescriptions, RegionUserModel regionUserModel, MailAttachmentOwnedSkins ownedSkins, INow now) { }

	protected virtual void OnUpdate() { }

	private void UpdateExpirationTimer() { }

	private void UpdateIndicator() { }

	private void UpdateStatus() { }

}

