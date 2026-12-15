namespace Models.References.Realm;

[Extension]
public static class SettlementBuildingWithParamsBinarySerializer
{

	[Extension]
	public static bool TryReadSettlementBuildingWithParams(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, out SettlementBuildingWithParams value0) { }

	[Extension]
	public static void WriteSettlementBuildingWithParams(IBinaryWriteStream stream0, SettlementBuildingWithParams value) { }

}

