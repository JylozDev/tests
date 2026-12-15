namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "ConsumableItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ConsumableItemTypeViewDescription")]
public class ConsumableItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public ConsumableItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

