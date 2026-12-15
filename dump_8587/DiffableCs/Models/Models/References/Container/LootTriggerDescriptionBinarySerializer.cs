namespace Models.References.Container;

[Extension]
public static class LootTriggerDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLootTriggerDescription(IBinaryReadStream stream0, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out LootTriggerDescription value0) { }

	[Extension]
	public static void WriteLootTriggerDescription(IBinaryWriteStream stream0, LootTriggerDescription value) { }

}

