namespace Models.Messages.PlotBuildingDefenseSlot;

public abstract class UnsetDefenseBlockSlotMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _defenseBlockSlot; //Field offset: 0x28

	public DefenseBlockModuleSlotDescription DefenseBlockSlot
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	protected UnsetDefenseBlockSlotMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum, int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot) { }

	protected UnsetDefenseBlockSlotMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum) { }

	public DefenseBlockModuleSlotDescription get_DefenseBlockSlot() { }

	public int get_EntityId() { }

}

