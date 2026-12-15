namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "HelicopterItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/HelicopterItemTypeViewDescription")]
public class HelicopterItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public HelicopterItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

