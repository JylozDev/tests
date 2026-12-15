namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "BillOfSaleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BillOfSaleItemTypeViewDescription")]
public class BillOfSaleItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public BillOfSaleItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

