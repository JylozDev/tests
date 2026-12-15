namespace Models.Messages.PlotBuildingDefenseSlot;

public class SwapInventoryWithSpecialModuleSlotMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SwapInventoryWithSpecialModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public SwapInventoryWithSpecialModuleSlotMessage() { }

	public virtual string get_Type() { }

}

