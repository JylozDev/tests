namespace Models.Models.CheckTakeLootObject;

public class CheckTakeLootObjectModel
{
	private readonly ComputedLocationDescription _location; //Field offset: 0x10
	private readonly Dictionary<Int32, AccessEntityModel> _accessEntities; //Field offset: 0x18
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x20

	public CheckTakeLootObjectModel(ComputedLocationDescription location, Dictionary<Int32, AccessEntityModel> accessEntities, Dictionary<Int32, IInteractEntityModel> interactEntities) { }

	private bool CheckAccessGranted(StaticLootObjectModel staticLootObjectModel) { }

	private bool CheckCanPayCost(IInventoryModel inventoryModel, ILootObjectModel lootObjectModel, out IInventorySlotModel costItemSlot) { }

	private bool CheckTake(ILootObjectModel lootObjectModel, int entityId, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot) { }

	public bool CheckTakeRandom(RandomLootObjectModel randomLootObjectModel, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot) { }

	public bool CheckTakeStatic(StaticLootObjectModel staticLootObjectModel, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot) { }

}

