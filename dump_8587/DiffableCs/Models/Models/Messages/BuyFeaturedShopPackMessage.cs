namespace Models.Messages;

public class BuyFeaturedShopPackMessage : Message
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

	public BuyFeaturedShopPackMessage(ShopPackDescription pack) { }

	public BuyFeaturedShopPackMessage() { }

	public ShopPackDescription get_Pack() { }

	public virtual string get_Type() { }

}

