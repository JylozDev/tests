namespace Models.Messages.PlotBuildingDefenseSlot;

public class SwapDefenseModuleSlotsMessage : SwapDefenseBlockSlotsMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SwapDefenseModuleSlotsMessage(int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot) { }

	public SwapDefenseModuleSlotsMessage() { }

	public virtual string get_Type() { }

}

