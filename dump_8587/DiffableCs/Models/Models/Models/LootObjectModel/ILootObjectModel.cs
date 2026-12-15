namespace Models.Models.LootObjectModel;

public interface ILootObjectModel
{

	public bool IsTaken
	{
		 get { } //Length: 0
	}

	public LootObjectItemDescription Item
	{
		 get { } //Length: 0
	}

	public bool get_IsTaken() { }

	public LootObjectItemDescription get_Item() { }

	public void Reset() { }

	public void Take() { }

}

