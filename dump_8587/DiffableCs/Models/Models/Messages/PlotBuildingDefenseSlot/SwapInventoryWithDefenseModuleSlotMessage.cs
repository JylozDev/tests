namespace Models.Messages.PlotBuildingDefenseSlot;

public class SwapInventoryWithDefenseModuleSlotMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SwapInventoryWithDefenseModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public SwapInventoryWithDefenseModuleSlotMessage() { }

	public virtual string get_Type() { }

}

