namespace Models.Utils.Extensions;

public static class InventoryTakeExtensions
{

	public static InventoryTakeMessage SingleCommandMessage(int entityId, InventoryTakeCommandTypeDescription type, InventorySlotDescription fromSlot, int toSlotIndex, int count) { }

	public static InventoryTakeMessage SinglePageMessage(int entityId, List<InventoryTakeCommand> commands) { }

}

