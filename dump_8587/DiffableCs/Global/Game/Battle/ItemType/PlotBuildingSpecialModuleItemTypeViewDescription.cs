namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "PlotBuildingSpecialModuleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingSpecialModuleItemTypeViewDescription")]
public class PlotBuildingSpecialModuleItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public PlotBuildingSpecialModuleItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

