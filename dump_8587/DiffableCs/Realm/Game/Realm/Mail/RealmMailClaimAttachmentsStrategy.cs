namespace Game.Realm.Mail;

public class RealmMailClaimAttachmentsStrategy : IMailClaimAttachmentsStrategy
{

	public RealmMailClaimAttachmentsStrategy() { }

	public override bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand>& commands) { }

	public override bool CanClaimAttachmentsHere() { }

	public override bool CanClaimAttachmentsNow() { }

	public override bool InventoryChanged() { }

}

