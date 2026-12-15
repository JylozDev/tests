namespace Models.Messages.PlotBuildingDefenseSlot;

public class UnsetDefenseModuleSlotMessage : UnsetDefenseBlockSlotMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UnsetDefenseModuleSlotMessage(int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot) { }

	public UnsetDefenseModuleSlotMessage() { }

	public virtual string get_Type() { }

}

