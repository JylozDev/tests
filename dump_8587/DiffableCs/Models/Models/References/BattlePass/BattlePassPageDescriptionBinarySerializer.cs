namespace Models.References.BattlePass;

[Extension]
public static class BattlePassPageDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<BattlePassFreeRewardDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<BattlePassPremiumRewardDescription> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <WriteBattlePassPageDescription>b__0_0(IBinaryWriteStream stream1, BattlePassFreeRewardDescription value1) { }

		internal void <WriteBattlePassPageDescription>b__0_1(IBinaryWriteStream stream1, BattlePassPremiumRewardDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x18
		public ReadOnlyEnum<CarDescription> CarDescriptionEnum; //Field offset: 0x20
		public ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum; //Field offset: 0x28
		public ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum; //Field offset: 0x30
		public ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum; //Field offset: 0x38
		public ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum; //Field offset: 0x40
		public ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum; //Field offset: 0x48
		public ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum; //Field offset: 0x50
		public ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum; //Field offset: 0x58
		public ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum; //Field offset: 0x60

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadBattlePassPageDescription>b__0(IBinaryReadStream stream1, out BattlePassFreeRewardDescription value1) { }

		internal bool <TryReadBattlePassPageDescription>b__1(IBinaryReadStream stream1, out BattlePassPremiumRewardDescription value1) { }

	}


	[Extension]
	public static bool TryReadBattlePassPageDescription(IBinaryReadStream stream0, ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out BattlePassPageDescription value0) { }

	[Extension]
	public static void WriteBattlePassPageDescription(IBinaryWriteStream stream0, BattlePassPageDescription value) { }

}

