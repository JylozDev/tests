namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CarItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CarItemTypeViewDescription")]
public class CarItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CarItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

