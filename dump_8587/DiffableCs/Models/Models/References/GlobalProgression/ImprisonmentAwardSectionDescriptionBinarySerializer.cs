namespace Models.References.GlobalProgression;

[Extension]
public static class ImprisonmentAwardSectionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<ImprisonmentAwardItemDescription> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteImprisonmentAwardSectionDescription>b__0_0(IBinaryWriteStream stream1, ImprisonmentAwardItemDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<CarDescription> CarDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum; //Field offset: 0x18
		public ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum; //Field offset: 0x20
		public ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum; //Field offset: 0x28
		public ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum; //Field offset: 0x30
		public ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum; //Field offset: 0x38
		public ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum; //Field offset: 0x40
		public ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum; //Field offset: 0x48
		public ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum; //Field offset: 0x50

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadImprisonmentAwardSectionDescription>b__0(IBinaryReadStream stream1, out ImprisonmentAwardItemDescription value1) { }

	}


	[Extension]
	public static bool TryReadImprisonmentAwardSectionDescription(IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out ImprisonmentAwardSectionDescription value0) { }

	[Extension]
	public static void WriteImprisonmentAwardSectionDescription(IBinaryWriteStream stream0, ImprisonmentAwardSectionDescription value) { }

}

