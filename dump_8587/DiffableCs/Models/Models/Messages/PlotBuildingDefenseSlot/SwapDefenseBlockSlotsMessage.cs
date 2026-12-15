namespace Models.Messages.PlotBuildingDefenseSlot;

public abstract class SwapDefenseBlockSlotsMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _firstSlot; //Field offset: 0x28
	private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _secondSlot; //Field offset: 0x30

	public int EntityId
	{
		 get { } //Length: 70
	}

	public DefenseBlockModuleSlotDescription FirstSlot
	{
		 get { } //Length: 70
	}

	public DefenseBlockModuleSlotDescription SecondSlot
	{
		 get { } //Length: 70
	}

	protected SwapDefenseBlockSlotsMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum, int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot) { }

	protected SwapDefenseBlockSlotsMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum) { }

	public int get_EntityId() { }

	public DefenseBlockModuleSlotDescription get_FirstSlot() { }

	public DefenseBlockModuleSlotDescription get_SecondSlot() { }

}

