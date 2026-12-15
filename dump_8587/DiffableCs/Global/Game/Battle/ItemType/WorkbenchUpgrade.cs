namespace Game.Battle.ItemType;

public class WorkbenchUpgrade
{
	[SerializeField]
	public IdentifiedProperty<InventoryItemDescription> Id; //Field offset: 0x10
	[SerializeField]
	public LocalizedString TooltipDescription; //Field offset: 0x18

	public WorkbenchUpgrade() { }

}

