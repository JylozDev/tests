namespace Game.Battle.Inventory;

public interface IItemMoveContext
{

	public int Ammo
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 0
	}

	public int CumulativePoints
	{
		 get { } //Length: 0
	}

	public int Durability
	{
		 get { } //Length: 0
	}

	public IInventoryItemModel ItemModel
	{
		 get { } //Length: 0
	}

	public IRevealContainerModel RevealContainerModel
	{
		 get { } //Length: 0
	}

	public bool Revealed
	{
		 get { } //Length: 0
	}

	public int get_Ammo() { }

	public int get_Count() { }

	public int get_CumulativePoints() { }

	public int get_Durability() { }

	public IInventoryItemModel get_ItemModel() { }

	public IRevealContainerModel get_RevealContainerModel() { }

	public bool get_Revealed() { }

}

