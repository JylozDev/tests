namespace Models.Messages;

public class SetCarSirenEnableMessage : Message
{
	private readonly IPrimitiveData<Boolean> _isEnabled; //Field offset: 0x20

	public bool IsEnabled
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetCarSirenEnableMessage(bool isEnabled) { }

	public SetCarSirenEnableMessage() { }

	public bool get_IsEnabled() { }

	public virtual string get_Type() { }

}

