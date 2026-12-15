namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "OutbuildingItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/OutbuildingItemTypeViewDescription")]
public class OutbuildingItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public OutbuildingItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

