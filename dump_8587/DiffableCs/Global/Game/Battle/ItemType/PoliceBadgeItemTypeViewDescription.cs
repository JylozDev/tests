namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "PoliceBadgeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PoliceBadgeItemTypeViewDescription")]
public class PoliceBadgeItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public PoliceBadgeItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

