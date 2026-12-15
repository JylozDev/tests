namespace Models.References.Debt;

[Extension]
public static class DebtRewardItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadDebtRewardItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, out DebtRewardItemDescription value0) { }

	[Extension]
	public static void WriteDebtRewardItemDescription(IBinaryWriteStream stream0, DebtRewardItemDescription value) { }

}

