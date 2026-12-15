namespace Models.Messages.Settlement;

public abstract class GarageVehicleInventoryMessage : Message
{
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x0
	private readonly BattleEntityIdData _entityId; //Field offset: 0x0
	private readonly IPrimitiveData<T> _vehicleSlot; //Field offset: 0x0

	public int EntityId
	{
		 get { } //Length: 60
	}

	public InventorySlotDescription InventorySlotDescription
	{
		 get { } //Length: 70
	}

	public T VehicleSlot
	{
		 get { } //Length: 70
	}

	protected GarageVehicleInventoryMessage`1(ReadOnlyEnum<T> enum, int entityId, InventorySlotDescription inventorySlotDescription, T vehicleSlot) { }

	protected GarageVehicleInventoryMessage`1(ReadOnlyEnum<T> enum) { }

	public int get_EntityId() { }

	public InventorySlotDescription get_InventorySlotDescription() { }

	public T get_VehicleSlot() { }

}

