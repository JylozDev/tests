namespace Game.Global.Mail.Updaters;

public class MailboxCapacityCounterViewUpdater : IUpdater
{
	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly MailDialogView _view; //Field offset: 0x18
	private readonly MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x20
	private int _wasMailboxCount; //Field offset: 0x28
	private bool _wasHasDeletableMail; //Field offset: 0x2C
	private bool _wasInit; //Field offset: 0x2D

	public MailboxCapacityCounterViewUpdater(MailboxModel mailboxModel, MailDialogView view, MailAttachmentOwnedSkins ownedSkins) { }

	private bool HasDeletableMail() { }

	private void Refresh() { }

	public override void Update() { }

}

