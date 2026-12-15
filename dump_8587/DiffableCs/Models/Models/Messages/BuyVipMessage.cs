namespace Models.Messages;

public class BuyVipMessage : Message
{
	private readonly IPrimitiveData<VipTariffDescription> _tariff; //Field offset: 0x20

	public VipTariffDescription Tariff
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyVipMessage(VipTariffDescription tariff) { }

	public BuyVipMessage() { }

	public VipTariffDescription get_Tariff() { }

	public virtual string get_Type() { }

}

