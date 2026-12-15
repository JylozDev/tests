namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "AmmoItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/AmmoItemTypeViewDescription")]
public class AmmoItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public AmmoItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

