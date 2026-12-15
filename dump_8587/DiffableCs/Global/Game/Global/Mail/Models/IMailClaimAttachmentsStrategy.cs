namespace Game.Global.Mail.Models;

public interface IMailClaimAttachmentsStrategy
{

	public bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand>& commands) { }

	public bool CanClaimAttachmentsHere() { }

	public bool CanClaimAttachmentsNow() { }

	public bool InventoryChanged() { }

}

