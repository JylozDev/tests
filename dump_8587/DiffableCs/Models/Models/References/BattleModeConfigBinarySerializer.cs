namespace Models.References;

[Extension]
public static class BattleModeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadBattleModeConfig(IBinaryReadStream stream0, ReadOnlyEnum<BattleModeDescription> BattleModeDescriptionEnum, out BattleModeConfig value0) { }

	[Extension]
	public static void WriteBattleModeConfig(IBinaryWriteStream stream0, BattleModeConfig value) { }

}

