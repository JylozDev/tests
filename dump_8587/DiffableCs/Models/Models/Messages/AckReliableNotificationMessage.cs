namespace Models.Messages;

public class AckReliableNotificationMessage : Message
{
	private readonly IPrimitiveData<ReliableNotificationDescription> _notification; //Field offset: 0x20

	public ReliableNotificationDescription Notification
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public AckReliableNotificationMessage(ReliableNotificationDescription notification) { }

	public AckReliableNotificationMessage() { }

	public ReliableNotificationDescription get_Notification() { }

	public virtual string get_Type() { }

}

