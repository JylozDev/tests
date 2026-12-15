namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "FurnitureItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/FurnitureItemTypeViewDescription")]
public class FurnitureItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public FurnitureItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

