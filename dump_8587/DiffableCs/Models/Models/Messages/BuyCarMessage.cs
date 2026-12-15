namespace Models.Messages;

public class BuyCarMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCarMessage(CarDescription car) { }

	public BuyCarMessage() { }

	public CarDescription get_Car() { }

	public virtual string get_Type() { }

}

