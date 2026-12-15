namespace Models.References.Inventory;

[Extension]
public static class UsableItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadUsableItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<BattleCharacterAnimatorLayerDescription> BattleCharacterAnimatorLayerDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorStateDescription> BattleCharacterAnimatorStateDescriptionEnum, ReadOnlyEnum<HealItemDescription> HealItemDescriptionEnum, ReadOnlyEnum<RestoreArmorDescription> RestoreArmorDescriptionEnum, ReadOnlyEnum<TimeEffectDescription> TimeEffectDescriptionEnum, ReadOnlyEnum<UsableItemTypeDescription> UsableItemTypeDescriptionEnum, out UsableItemDescription value0) { }

	[Extension]
	public static void WriteUsableItemDescription(IBinaryWriteStream stream0, UsableItemDescription value) { }

}

