namespace Models.Messages;

public class CheatUnlockHelicopterMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _description; //Field offset: 0x20

	public HelicopterDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatUnlockHelicopterMessage(HelicopterDescription description) { }

	public CheatUnlockHelicopterMessage() { }

	public HelicopterDescription get_Description() { }

	public virtual string get_Type() { }

}

