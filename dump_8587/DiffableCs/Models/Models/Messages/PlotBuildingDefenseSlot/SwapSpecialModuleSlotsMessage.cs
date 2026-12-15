namespace Models.Messages.PlotBuildingDefenseSlot;

public class SwapSpecialModuleSlotsMessage : SwapDefenseBlockSlotsMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SwapSpecialModuleSlotsMessage(int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot) { }

	public SwapSpecialModuleSlotsMessage() { }

	public virtual string get_Type() { }

}

