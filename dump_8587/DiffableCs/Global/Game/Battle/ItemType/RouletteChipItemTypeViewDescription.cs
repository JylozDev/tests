namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "RouletteChipItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/RouletteChipItemTypeViewDescription")]
public class RouletteChipItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public RouletteChipItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

