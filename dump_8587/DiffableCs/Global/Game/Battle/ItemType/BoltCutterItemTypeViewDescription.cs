namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "BoltCutterItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BoltCutterItemTypeViewDescription")]
public class BoltCutterItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public BoltCutterItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

