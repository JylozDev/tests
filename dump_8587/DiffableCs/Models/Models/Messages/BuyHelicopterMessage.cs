namespace Models.Messages;

public class BuyHelicopterMessage : Message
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

	public BuyHelicopterMessage(HelicopterDescription helicopter) { }

	public BuyHelicopterMessage() { }

	public HelicopterDescription get_Helicopter() { }

	public virtual string get_Type() { }

}

