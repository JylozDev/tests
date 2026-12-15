namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "SellItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/SellItemTypeViewDescription")]
public class SellItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public SellItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

