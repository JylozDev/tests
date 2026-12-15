namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "LockpickItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/LockpickItemTypeViewDescription")]
public class LockpickItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public LockpickItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

