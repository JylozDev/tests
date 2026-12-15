namespace Game.Global.Mail.Updaters;

public class MailboxModelUpdater : IUpdater
{
	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private long _lastChangeTs; //Field offset: 0x18

	public MailboxModelUpdater(MailboxModel mailboxModel) { }

	private void Refresh() { }

	public override void Update() { }

}

