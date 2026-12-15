namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CompoundWallItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CompoundWallItemTypeViewDescription")]
public class CompoundWallItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CompoundWallItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

