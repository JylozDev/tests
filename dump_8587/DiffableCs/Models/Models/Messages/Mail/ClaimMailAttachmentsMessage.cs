namespace Models.Messages.Mail;

public class ClaimMailAttachmentsMessage : Message
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MailClaimItemAttachmentCommandData> <>9__4_0; //Field offset: 0x8
		public static Func<MailClaimItemAttachmentCommandData, MailClaimItemAttachmentCommand> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal MailClaimItemAttachmentCommandData <.ctor>b__4_0() { }

		internal MailClaimItemAttachmentCommand <GetCommands>b__7_0(MailClaimItemAttachmentCommandData command) { }

	}

	private readonly IPrimitiveData<Int32> _mailId; //Field offset: 0x20
	private readonly ListData<MailClaimItemAttachmentCommandData> _commands; //Field offset: 0x28

	public int MailId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ClaimMailAttachmentsMessage(int mailId) { }

	public ClaimMailAttachmentsMessage(int mailId, IReadOnlyList<MailClaimItemAttachmentCommand> commands) { }

	public ClaimMailAttachmentsMessage() { }

	public int get_MailId() { }

	public virtual string get_Type() { }

	public List<MailClaimItemAttachmentCommand> GetCommands() { }

}

