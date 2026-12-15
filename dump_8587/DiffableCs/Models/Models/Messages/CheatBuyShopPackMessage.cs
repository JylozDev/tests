namespace Models.Messages;

public class CheatBuyShopPackMessage : Message
{
	private readonly IPrimitiveData<ShopPackDescription> _pack; //Field offset: 0x20

	public ShopPackDescription Pack
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatBuyShopPackMessage(ShopPackDescription pack) { }

	public CheatBuyShopPackMessage() { }

	public ShopPackDescription get_Pack() { }

	public virtual string get_Type() { }

}

