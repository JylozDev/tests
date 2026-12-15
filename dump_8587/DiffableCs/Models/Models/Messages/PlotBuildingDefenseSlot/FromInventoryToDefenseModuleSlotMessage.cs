namespace Models.Messages.PlotBuildingDefenseSlot;

public class FromInventoryToDefenseModuleSlotMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromInventoryToDefenseModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public FromInventoryToDefenseModuleSlotMessage() { }

	public virtual string get_Type() { }

}

