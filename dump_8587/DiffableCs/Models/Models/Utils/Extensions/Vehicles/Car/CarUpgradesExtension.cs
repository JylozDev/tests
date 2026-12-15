namespace Models.Utils.Extensions.Vehicles.Car;

[Extension]
public static class CarUpgradesExtension
{

	public static bool CanCarUseUpgradesHolder(ICarUpgradeDescription carUpgradeDescription, PlayerBattleModel playerBattleModel, int carEntityId) { }

	[Extension]
	public static void Clear(CarUpgradesSlotsModel upgradesSlotsModel, IPlotCarModel plotCarModel, WorldEntitiesModel worldEntitiesModel) { }

	private static bool ClearSlotsFrom(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel, ReadOnlyEnum<TCarUpgradeSlotDescription> slotDescriptions, int firstSlotIndex) { }

	[Extension]
	public static bool ClearUnavailable(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription) { }

	[Extension]
	public static void ClearUnavailable(CarUpgradesSlotsModel upgradesSlotsModel, IPlotCarModel plotCarModel, WorldEntitiesModel worldEntitiesModel) { }

	private static void CollectCarUpgradeSlotItemAndUnsetSlot(IPrimitiveModel<T> slotModel, List<InventoryItem> items) { }

	private static void CollectCarUpgradeSlotItemAndUnsetSlot(ICarTrunkInventoryUpgradeSlotsModel<TSlot, TUpgrade> slotsModel, List<InventoryItem> items) { }

	public static void CollectItemsAndUnsetUpgradeSlots(CarUpgradesSlotsModel upgradesSlotsModel, List<InventoryItem> items) { }

	[Extension]
	public static int GetAdditionalCargoInventorySlots(CarUpgradesSlotsModel upgradesSlotsModel) { }

	[Extension]
	public static int GetAdditionalInventoryLines(CarUpgradesSlotsModel upgradesSlotsModel) { }

	public static int GetAssetsValue(CarUpgradesSlotsModel upgradesSlotsModel) { }

	public static float GetBWBlockFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetBWLatFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetBWLongFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static CarUpgradesInfo GetCarUpgradesInfoFromData(CarUpgradesSlotsData data) { }

	private static int GetCarUpgradeSlotAssetValue(IPrimitiveModel<T> upgradeSlotModel) { }

	private static int GetCarUpgradeSlotAssetValue(ICarTrunkInventoryUpgradeSlotsModel<TSlot, TUpgrade> upgradeSlotsModel) { }

	public static CarUpgradesInfo GetDefaultCarUpgradesInfo() { }

	public static float GetForwardDriveForceAcceleration(CarTransmissionSettingsModel transmissionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetForwardMaxVelocityWithoutUpgrades(CarHandling handling) { }

	public static float GetForwardMaxVelocityWithUpgrades(CarHandling handling, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetFWBlockFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetFWLatFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static float GetFWLongFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public static void SetCarUpgradesData(CarUpgradesSlotsData data, CarUpgradesInfo info) { }

	public static void SetUpgrades(CarUpgradesSlotsModel slotsModel, CarUpgradesInfo info) { }

	private static bool TryGetCarDescription(WorldEntitiesModel worldEntitiesModel, int entityId, out CarDescription carDescription) { }

	public static bool TryGetCarUpgradeDescription(InventoryItemDescription item, out CarUpgradeDescription carUpgradeDescription) { }

	public static bool TryGetCarUpgradesData(WorldEntitiesModel worldEntitiesModel, int entityId, out CarUpgradesSlotsModel upgradesSlotsModel, out UpgradesSlotsSource upgradesSlotsSource, out CarDescription carDescription) { }

	public static bool TryGetCarUpgradeType(InventoryItemDescription item, out CarUpgradeType carUpgradeType) { }

	private static bool TryGetUpgradeSlots(WorldEntitiesModel worldEntitiesModel, int entityId, out CarUpgradesSlotsModel upgradesSlotsModel, out UpgradesSlotsSource upgradesSlotsSource) { }

	[Extension]
	public static void UpdateAdditionalInventorySlotsAndLines(CarUpgradesSlotsModel upgradesSlotsModel, IPrimitiveModel<Int32> inventoryAdditionalLines, IPrimitiveModel<Int32> cargoInventoryAdditionalSlots) { }

}

