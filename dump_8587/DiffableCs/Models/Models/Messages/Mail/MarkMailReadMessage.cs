namespace Models.Messages.Mail;

public class MarkMailReadMessage : Message
{
	private readonly IPrimitiveData<Int32> _mailId; //Field offset: 0x20

	public int MailId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public MarkMailReadMessage(int mailId) { }

	public MarkMailReadMessage() { }

	public int get_MailId() { }

	public virtual string get_Type() { }

}

