namespace Models.Messages.PlotBuildingDefenseSlot;

public class FromInventoryToSpecialModuleSlotMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromInventoryToSpecialModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public FromInventoryToSpecialModuleSlotMessage() { }

	public virtual string get_Type() { }

}

