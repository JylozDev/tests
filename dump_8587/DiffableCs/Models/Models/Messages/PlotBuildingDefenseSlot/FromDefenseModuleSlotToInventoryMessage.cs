namespace Models.Messages.PlotBuildingDefenseSlot;

public class FromDefenseModuleSlotToInventoryMessage : DefenseBlockSlotInventoryMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromDefenseModuleSlotToInventoryMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	public FromDefenseModuleSlotToInventoryMessage() { }

	public virtual string get_Type() { }

}

