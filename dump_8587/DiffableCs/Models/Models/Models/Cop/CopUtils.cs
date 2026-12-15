namespace Models.Models.Cop;

public static class CopUtils
{
	private static readonly PickupLootResult _pickupLootResult; //Field offset: 0x0

	private static CopUtils() { }

	public static void CheckDisconnectTimersAndReturnCopPresetPrice(long layerDisconnectTimerTs, BattleCharacterModel battleCharacterModel, long now, IItemActionsController itemActionsController, IInventoryModel policeBadgeInventory) { }

	public static void CheckDisconnectTimersAndReturnCopPresetPrice(long layerDisconnectTimerTs, long personalDisconnectTs, long now, CopPresetDescription copPresetDescription, IItemActionsController itemActionsController, IInventoryModel inventoryModel, IPocketsModel pocketsModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, IInventoryModel policeBadgeInventory, PoliceBadgeRepositoryAmountsModel policeBadgeRepositoryAmountsModel) { }

	public static CopPresetDescription GetDefaultCopPreset(long now, long realmStartTs) { }

	public static bool IsDefaultCopPreset(CopPresetDescription copPresetDescription) { }

	public static bool IsFreeCopPreset(long now, BattleCharacterModel battleCharacterModel, CopPresetDescription copPresetDescription) { }

	public static bool IsPresetAvailable(CopPresetDescription copPresetDescription, long now, long realmStartTs) { }

	public static void SetCopPreset(BattleCharacterModel battleCharacterModel, CopPresetDescription copPresetDescription, bool isFree) { }

}

