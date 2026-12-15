namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CashItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CashItemTypeViewDescription")]
public class CashItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CashItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

