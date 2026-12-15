namespace Models.Messages.Mail;

public class CheatAddMailMessage : Message
{
	private readonly IPrimitiveData<MailDescription> _description; //Field offset: 0x20
	private readonly MailAttachmentsData _attachmentsData; //Field offset: 0x28

	public MailAttachments Attachments
	{
		 get { } //Length: 11
	}

	public MailDescription Description
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatAddMailMessage(MailDescription description, MailAttachments attachments) { }

	public CheatAddMailMessage() { }

	public MailAttachments get_Attachments() { }

	public MailDescription get_Description() { }

	public virtual string get_Type() { }

}

