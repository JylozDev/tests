namespace Models.Data.Inbox;

public class InboxData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<TransactionDescription> <Transaction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<MailDescription> <Mail>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly MailAttachmentsData <MailAttachments>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<MailDescription> Mail
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentsData MailAttachments
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<TransactionDescription> Transaction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InboxData() { }

	[CompilerGenerated]
	public IPrimitiveData<MailDescription> get_Mail() { }

	[CompilerGenerated]
	public MailAttachmentsData get_MailAttachments() { }

	[CompilerGenerated]
	public IPrimitiveData<TransactionDescription> get_Transaction() { }

}

