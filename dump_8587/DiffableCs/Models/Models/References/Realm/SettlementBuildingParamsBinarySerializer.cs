namespace Models.References.Realm;

[Extension]
public static class SettlementBuildingParamsBinarySerializer
{

	[Extension]
	public static bool TryReadSettlementBuildingParams(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out SettlementBuildingParams value0) { }

	[Extension]
	public static void WriteSettlementBuildingParams(IBinaryWriteStream stream0, SettlementBuildingParams value) { }

}

