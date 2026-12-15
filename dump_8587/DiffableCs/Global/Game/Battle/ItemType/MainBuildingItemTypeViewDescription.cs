namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "MainBuildingItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/MainBuildingItemTypeViewDescription")]
public class MainBuildingItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public MainBuildingItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

