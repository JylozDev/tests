namespace Models.Messages;

public class CheatUnlockCarMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _description; //Field offset: 0x20

	public CarDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatUnlockCarMessage(CarDescription description) { }

	public CheatUnlockCarMessage() { }

	public CarDescription get_Description() { }

	public virtual string get_Type() { }

}

