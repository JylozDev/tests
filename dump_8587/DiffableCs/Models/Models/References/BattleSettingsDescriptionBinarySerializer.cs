namespace Models.References;

[Extension]
public static class BattleSettingsDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadBattleSettingsDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationCharacterSlotsDescription> LocationCharacterSlotsDescriptionEnum, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out BattleSettingsDescription value0) { }

	[Extension]
	public static void WriteBattleSettingsDescription(IBinaryWriteStream stream0, BattleSettingsDescription value) { }

}

