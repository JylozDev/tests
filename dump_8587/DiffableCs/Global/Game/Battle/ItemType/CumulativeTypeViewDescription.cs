namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CumulativeTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CumulativeTypeViewDescription")]
public class CumulativeTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CumulativeTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

