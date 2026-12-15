namespace Models.References.Cargo;

[Extension]
public static class CargoDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCargoDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewardDescriptionEnum, ReadOnlyEnum<CumulativeCargoDescription> CumulativeCargoDescriptionEnum, out CargoDescription value0) { }

	[Extension]
	public static void WriteCargoDescription(IBinaryWriteStream stream0, CargoDescription value) { }

}

