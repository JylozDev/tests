namespace Models.Messages.Settlement;

public abstract class GarageSwapPlotVehicleWithInventoryMessage : Message
{
	private readonly IPrimitiveData<T> _vehicleSlot; //Field offset: 0x0
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot; //Field offset: 0x0
	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot; //Field offset: 0x0
	private readonly BattleEntityIdData _entityId; //Field offset: 0x0

	public int EntityId
	{
		 get { } //Length: 60
	}

	public InventorySlotDescription FromInventorySlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription ToInventorySlot
	{
		 get { } //Length: 70
	}

	public T VehicleSlot
	{
		 get { } //Length: 70
	}

	protected GarageSwapPlotVehicleWithInventoryMessage`1(ReadOnlyEnum<T> enum, int entityId, T vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot) { }

	protected GarageSwapPlotVehicleWithInventoryMessage`1(ReadOnlyEnum<T> enum) { }

	public int get_EntityId() { }

	public InventorySlotDescription get_FromInventorySlot() { }

	public InventorySlotDescription get_ToInventorySlot() { }

	public T get_VehicleSlot() { }

}

