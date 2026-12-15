namespace Models.Utils.Extensions;

public static class ImprisonmentAwardExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, List`1<ImprisonmentAwardItemDescription>>, ImprisonmentAwardSectionDescription> <>9__0_0; //Field offset: 0x8
		public static Comparison<ImprisonmentAwardSectionDescription> <>9__0_1; //Field offset: 0x10
		public static Func<CharacterBodyDescription, Int32> <>9__1_0; //Field offset: 0x18
		public static Func<CharacterBodyDescription, Boolean> <>9__1_1; //Field offset: 0x20
		public static Func<CharacterFBodyDescription, Int32> <>9__1_2; //Field offset: 0x28
		public static Func<CharacterFBodyDescription, Boolean> <>9__1_3; //Field offset: 0x30
		public static Func<CharacterBagDescription, Int32> <>9__1_4; //Field offset: 0x38
		public static Func<CharacterBagDescription, Boolean> <>9__1_5; //Field offset: 0x40
		public static Func<CharacterMaskDescription, Int32> <>9__1_6; //Field offset: 0x48
		public static Func<CharacterMaskDescription, Boolean> <>9__1_7; //Field offset: 0x50
		public static Func<CharacterKeychainDescription, Int32> <>9__1_8; //Field offset: 0x58
		public static Func<CharacterKeychainDescription, Boolean> <>9__1_9; //Field offset: 0x60
		public static Func<WeaponSkinDescription, Int32> <>9__1_10; //Field offset: 0x68
		public static Func<WeaponSkinDescription, Boolean> <>9__1_11; //Field offset: 0x70
		public static Func<EmotionDescription, Int32> <>9__1_12; //Field offset: 0x78
		public static Func<EmotionDescription, Boolean> <>9__1_13; //Field offset: 0x80
		public static Func<CarDescription, Int32> <>9__1_14; //Field offset: 0x88
		public static Func<CarDescription, Boolean> <>9__1_15; //Field offset: 0x90
		public static Func<HelicopterDescription, Int32> <>9__1_16; //Field offset: 0x98
		public static Func<HelicopterDescription, Boolean> <>9__1_17; //Field offset: 0xA0
		public static Func<ImprisonmentAwardItemDescription, Boolean> <>9__11_0; //Field offset: 0xA8
		public static Func<ImprisonmentAwardItemDescription, Boolean> <>9__11_1; //Field offset: 0xB0

		private static <>c() { }

		public <>c() { }

		internal ImprisonmentAwardSectionDescription <CreateEnum>b__0_0(KeyValuePair<Int32, List`1<ImprisonmentAwardItemDescription>> item) { }

		internal int <CreateEnum>b__0_1(ImprisonmentAwardSectionDescription item1, ImprisonmentAwardSectionDescription item2) { }

		internal int <FillSetItems>b__1_0(CharacterBodyDescription skin) { }

		internal bool <FillSetItems>b__1_1(CharacterBodyDescription skin) { }

		internal int <FillSetItems>b__1_10(WeaponSkinDescription skin) { }

		internal bool <FillSetItems>b__1_11(WeaponSkinDescription skin) { }

		internal int <FillSetItems>b__1_12(EmotionDescription skin) { }

		internal bool <FillSetItems>b__1_13(EmotionDescription skin) { }

		internal int <FillSetItems>b__1_14(CarDescription skin) { }

		internal bool <FillSetItems>b__1_15(CarDescription skin) { }

		internal int <FillSetItems>b__1_16(HelicopterDescription skin) { }

		internal bool <FillSetItems>b__1_17(HelicopterDescription skin) { }

		internal int <FillSetItems>b__1_2(CharacterFBodyDescription skin) { }

		internal bool <FillSetItems>b__1_3(CharacterFBodyDescription skin) { }

		internal int <FillSetItems>b__1_4(CharacterBagDescription skin) { }

		internal bool <FillSetItems>b__1_5(CharacterBagDescription skin) { }

		internal int <FillSetItems>b__1_6(CharacterMaskDescription skin) { }

		internal bool <FillSetItems>b__1_7(CharacterMaskDescription skin) { }

		internal int <FillSetItems>b__1_8(CharacterKeychainDescription skin) { }

		internal bool <FillSetItems>b__1_9(CharacterKeychainDescription skin) { }

		internal bool <GetItemsForIndex>b__11_0(ImprisonmentAwardItemDescription item) { }

		internal bool <GetItemsForIndex>b__11_1(ImprisonmentAwardItemDescription item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public TattooDescription tattooDescription; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal TattooDescription <CreateEnum>b__2() { }

	}


	private static void AddSkins(ReadOnlyEnum<TSkin> skins, Func<TSkin, Int32> requiredYearsFunc, int startYears, int endYears, Dictionary<Int32, List`1<ImprisonmentAwardItemDescription>> setDict, Func<TSkin, Boolean> skipCondition) { }

	public static IEnumItem ClaimItem(ImprisonmentAwardItemDescription itemDescription, BattleCharacterModel battleCharacterModel, TattooDescription tattooDescription) { }

	private static TSkin ClaimItem(IOwnedItemsModel<TSkin> ownedItemsModel, TSkin skin) { }

	private static void ClaimTattoo(BattleCharacterModel battleCharacterModel, TattooDescription tattooDescription) { }

	public static ReadOnlyEnum<ImprisonmentAwardSetDescription> CreateEnum(References references) { }

	private static void FillSetItems(References references, TattooDescription tattooDescription, Dictionary<Int32, List`1<ImprisonmentAwardItemDescription>> setDict) { }

	public static ValueTuple<ImprisonmentAwardItemDescription, ImprisonmentAwardItemDescription> GetItemsForIndex(int index, ImprisonmentAwardSectionDescription sectionDescription) { }

	private static List<ImprisonmentAwardItemDescription> GetList(Dictionary<Int32, List`1<ImprisonmentAwardItemDescription>> setDict, int requiredYears) { }

	public static bool IsAllItemsClaimed(ImprisonmentAwardSectionDescription sectionDescription, PlayerBattleModel playerBattleModel, TattooDescription tattooDescription) { }

	public static bool IsItemClaimed(ImprisonmentAwardItemDescription itemDescription, PlayerBattleModel playerBattleModel, TattooDescription tattooDescription) { }

	private static bool IsItemClaimed(IOwnedItemsModel<TSkin> ownedItemsModel, TSkin skin) { }

	public static bool TryGetNextSetItem(ReadOnlyEnum<ImprisonmentAwardSetDescription> awardSets, int claimedYears, out ImprisonmentAwardSectionDescription sectionDescription, out TattooDescription tattooDescription) { }

}

