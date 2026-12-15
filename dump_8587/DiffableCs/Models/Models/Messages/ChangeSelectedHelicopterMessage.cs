namespace Models.Messages;

public class ChangeSelectedHelicopterMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x20

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeSelectedHelicopterMessage(HelicopterDescription description) { }

	public ChangeSelectedHelicopterMessage() { }

	public HelicopterDescription get_Helicopter() { }

	public virtual string get_Type() { }

}

