namespace Models.Utils.Extensions.Vehicles;

public static class VehicleTrunkExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<VehicleTrunkInventorySettingsDescription, Int32> <>9__11_0; //Field offset: 0x8
		public static Func<String, Int32, TrunkCargoInventoryCarUpgradeSlotDescription> <>9__11_1; //Field offset: 0x10
		public static Func<VehicleTrunkInventorySettingsDescription, Int32> <>9__12_0; //Field offset: 0x18
		public static Func<String, Int32, TrunkInventoryCarUpgradeSlotDescription> <>9__12_1; //Field offset: 0x20
		public static Func<VehicleTrunkInventorySettingsDescription, Int32> <>9__13_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal int <BuildMaxVehicleTrunkCellsSize>b__13_0(VehicleTrunkInventorySettingsDescription item) { }

		internal int <BuildTrunkCargoInventoryUpgradeSlotEnum>b__11_0(VehicleTrunkInventorySettingsDescription description) { }

		internal TrunkCargoInventoryCarUpgradeSlotDescription <BuildTrunkCargoInventoryUpgradeSlotEnum>b__11_1(string id, int index) { }

		internal int <BuildTrunkInventoryCarUpgradeSlotEnum>b__12_0(VehicleTrunkInventorySettingsDescription description) { }

		internal TrunkInventoryCarUpgradeSlotDescription <BuildTrunkInventoryCarUpgradeSlotEnum>b__12_1(string id, int index) { }

	}


	public static InventoryCellsSizeDescription BuildMaxVehicleLootCellsSize(int trunkLineLength, InventoryCellsSizeDescription vehicleTrunkMax, ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> trunkInventoryCarUpgradeSlots, ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> trunkCargoInventoryCarUpgradeSlots) { }

	public static InventoryCellsSizeDescription BuildMaxVehicleTrunkCellsSize(int trunkLineLength, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettingsDescriptions) { }

	public static ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> BuildTrunkCargoInventoryUpgradeSlotEnum(ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettings) { }

	public static ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> BuildTrunkInventoryCarUpgradeSlotEnum(ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettings) { }

	public static void ClearVehicleTrunk(int vehicleEntityId, WorldEntitiesModel worldEntitiesModel, ChangeVehicleTrunkEmptyFlagModel changeVehicleTrunkEmptyFlagModel) { }

	public static bool HasBreachAccess(int characterId, VehicleModel vehicleModel, BattleCharacterModel battleCharacterModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel) { }

	public static bool HasChangeInventoryAccess(int characterId, VehicleModel vehicleModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel) { }

	private static bool HasOwner(VehicleModel vehicleModel) { }

	public static bool HasRepairAccess(int characterId, VehicleModel vehicleModel, BattleCharacterModel battleCharacterModel, ICharacterSlotsModel characterSlotsModel) { }

	private static bool IsOwner(int characterId, VehicleModel vehicleModel, ICharacterSlotsModel characterSlotsModel) { }

	private static bool IsOwnerOrSamePartyOrSameClan(int characterId, VehicleModel vehicleModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel) { }

	public static bool IsVehicleTrunkEmpty(IInventoryModel inventoryModel, CargoInventoryModel cargoInventoryModel) { }

	private static bool TryGetCharacterPublicId(ICharacterSlotsModel characterSlotsModel, int characterId, out long characterPublicId) { }

	private static bool TryGetOwnerId(VehicleModel vehicleModel, out long ownerPublicId) { }

	public static void UpdateHasCargoAndHasFreeCargoSlot(CargoInventoryModel cargoInventoryModel, VehicleModel vehicleModel) { }

}

