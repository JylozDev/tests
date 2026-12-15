namespace Models.Messages.Inventory.Sell;

public abstract class SellItemMessage : Message
{

	public abstract int TraderEntityId
	{
		 get { } //Length: 0
	}

	protected SellItemMessage() { }

	public abstract int get_TraderEntityId() { }

}

