namespace Models.Messages.PlotBuildingDefenseSlot;

public class UnsetSpecialModuleSlotMessage : UnsetDefenseBlockSlotMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UnsetSpecialModuleSlotMessage(int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot) { }

	public UnsetSpecialModuleSlotMessage() { }

	public virtual string get_Type() { }

}

