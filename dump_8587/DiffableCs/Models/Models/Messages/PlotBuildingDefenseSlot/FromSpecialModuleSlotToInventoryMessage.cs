namespace Models.Messages.PlotBuildingDefenseSlot;

public class FromSpecialModuleSlotToInventoryMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromSpecialModuleSlotToInventoryMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public FromSpecialModuleSlotToInventoryMessage() { }

	public virtual string get_Type() { }

}

