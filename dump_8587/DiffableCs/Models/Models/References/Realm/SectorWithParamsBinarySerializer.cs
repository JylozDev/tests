namespace Models.References.Realm;

[Extension]
public static class SectorWithParamsBinarySerializer
{

	[Extension]
	public static bool TryReadSectorWithParams(IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out SectorWithParams value0) { }

	[Extension]
	public static void WriteSectorWithParams(IBinaryWriteStream stream0, SectorWithParams value) { }

}

