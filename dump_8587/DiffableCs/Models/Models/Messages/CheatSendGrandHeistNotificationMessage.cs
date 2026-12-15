namespace Models.Messages;

public class CheatSendGrandHeistNotificationMessage : Message
{
	private readonly IPrimitiveData<GrandHeistDescription> _grandHeist; //Field offset: 0x20

	public GrandHeistDescription GrandHeist
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSendGrandHeistNotificationMessage(GrandHeistDescription grandHeist) { }

	public CheatSendGrandHeistNotificationMessage() { }

	public GrandHeistDescription get_GrandHeist() { }

	public virtual string get_Type() { }

}

