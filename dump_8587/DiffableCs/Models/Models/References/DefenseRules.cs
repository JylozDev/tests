namespace Models.References;

public static class DefenseRules
{

	public static bool CanRaidDefenseBlock(int characterId, DefenseBlockPublicModel defenseBlockPublicModel, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel parties) { }

	public static bool CanRepairDefenseBlock(long now, int characterId, DefenseBlockPublicModel defenseBlockPublicModel, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel) { }

	public static bool HasAccessToEntityDueToRaided(int entityId, WorldEntitiesModel worldEntitiesModel) { }

	public static bool HasAccessToPlot(int characterId, int plotObjectId, PlotSlotDescription plotSlotDescription, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool HasAccessToSettlementLocationEntity(int characterId, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool IsAnyBuildingOnRaidLock(long now, PlotModel plotModel) { }

	public static bool IsEntityOnRaidLockPlot(long now, int entityId, WorldEntitiesModel worldEntitiesModel) { }

	public static bool IsPlotLaptopLockedByRaid(long now, int traderEntityId, NPCDescription description, WorldEntitiesModel worldEntitiesModel) { }

	public static bool IsRaidLockActive(long now, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static bool IsRaidLockActive(long now, long raidLockTs) { }

	public static bool TryGetDecoderItemSlot(IInventoryModel inventoryModel, out IInventorySlotModel slot) { }

	public static bool TryGetDefenseBlockPublicModelByEntity(int entityId, WorldEntitiesModel worldEntitiesModel, out DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static bool TryGetRaidLockEndTs(long now, PlotModel plotModel, out long raidLockEndTs) { }

}

