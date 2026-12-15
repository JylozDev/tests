namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CollectionTableUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CollectionTableUpgradeItemTypeViewDescription")]
public class CollectionTableUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CollectionTableUpgradeItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

