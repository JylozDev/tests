namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassPremiumRewardDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public CharacterBodyDescription bodySkin; //Field offset: 0x10
		public CharacterFBodyDescription fBodySkin; //Field offset: 0x18
		public CharacterBagDescription bagSkin; //Field offset: 0x20
		public CharacterMaskDescription maskSkin; //Field offset: 0x28
		public CharacterKeychainDescription keychainSkin; //Field offset: 0x30
		public WeaponSkinDescription weaponSkin; //Field offset: 0x38
		public EmotionDescription emotion; //Field offset: 0x40
		public CarDescription car; //Field offset: 0x48
		public HelicopterDescription helicopter; //Field offset: 0x50

		public <>c__DisplayClass78_0() { }

		internal CharacterBodyDescription <New>b__0() { }

		internal CharacterFBodyDescription <New>b__1() { }

		internal CharacterBagDescription <New>b__2() { }

		internal CharacterMaskDescription <New>b__3() { }

		internal CharacterKeychainDescription <New>b__4() { }

		internal WeaponSkinDescription <New>b__5() { }

		internal EmotionDescription <New>b__6() { }

		internal CarDescription <New>b__7() { }

		internal HelicopterDescription <New>b__8() { }

	}

	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <CryptoCoins>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<CharacterBodyDescription> <BodySkinFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CharacterFBodyDescription> <FBodySkinFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<CharacterBagDescription> <BagSkinFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CharacterMaskDescription> <MaskSkinFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<CharacterKeychainDescription> <KeychainSkinFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<WeaponSkinDescription> <WeaponSkinFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<EmotionDescription> <EmotionFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<CarDescription> <CarFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<HelicopterDescription> <HelicopterFunc>k__BackingField; //Field offset: 0x60

	public CharacterBagDescription BagSkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterBagDescription> BagSkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterBodyDescription BodySkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterBodyDescription> BodySkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarDescription Car
	{
		 get { } //Length: 37
	}

	public Func<CarDescription> CarFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public EmotionDescription Emotion
	{
		 get { } //Length: 37
	}

	public Func<EmotionDescription> EmotionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterFBodyDescription FBodySkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterFBodyDescription> FBodySkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 37
	}

	public Func<HelicopterDescription> HelicopterFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBagSkin
	{
		 get { } //Length: 49
	}

	public bool IsBodySkin
	{
		 get { } //Length: 49
	}

	public bool IsCar
	{
		 get { } //Length: 49
	}

	public bool IsCryptoCoins
	{
		 get { } //Length: 8
	}

	public bool IsEmotion
	{
		 get { } //Length: 49
	}

	public bool IsFBodySkin
	{
		 get { } //Length: 49
	}

	public bool IsHelicopter
	{
		 get { } //Length: 49
	}

	public bool IsKeychainSkin
	{
		 get { } //Length: 49
	}

	public bool IsMaskSkin
	{
		 get { } //Length: 49
	}

	public bool IsWeaponSkin
	{
		 get { } //Length: 49
	}

	public CharacterKeychainDescription KeychainSkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterKeychainDescription> KeychainSkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterMaskDescription MaskSkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterMaskDescription> MaskSkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Price
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public WeaponSkinDescription WeaponSkin
	{
		 get { } //Length: 37
	}

	public Func<WeaponSkinDescription> WeaponSkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassPremiumRewardDescription(int price, int cryptoCoinsPrice, int cryptoCoins, Func<CharacterBodyDescription> bodySkinFunc, Func<CharacterFBodyDescription> fBodySkinFunc, Func<CharacterBagDescription> bagSkinFunc, Func<CharacterMaskDescription> maskSkinFunc, Func<CharacterKeychainDescription> keychainSkinFunc, Func<WeaponSkinDescription> weaponSkinFunc, Func<EmotionDescription> emotionFunc, Func<CarDescription> carFunc, Func<HelicopterDescription> helicopterFunc) { }

	public bool ContainsSkin(IEnumItem skin) { }

	public static BattlePassPremiumRewardDescription Free(CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin) { }

	public static BattlePassPremiumRewardDescription Free(TItem item) { }

	public CharacterBagDescription get_BagSkin() { }

	[CompilerGenerated]
	public Func<CharacterBagDescription> get_BagSkinFunc() { }

	public CharacterBodyDescription get_BodySkin() { }

	[CompilerGenerated]
	public Func<CharacterBodyDescription> get_BodySkinFunc() { }

	public CarDescription get_Car() { }

	[CompilerGenerated]
	public Func<CarDescription> get_CarFunc() { }

	[CompilerGenerated]
	public int get_CryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public EmotionDescription get_Emotion() { }

	[CompilerGenerated]
	public Func<EmotionDescription> get_EmotionFunc() { }

	public CharacterFBodyDescription get_FBodySkin() { }

	[CompilerGenerated]
	public Func<CharacterFBodyDescription> get_FBodySkinFunc() { }

	public HelicopterDescription get_Helicopter() { }

	[CompilerGenerated]
	public Func<HelicopterDescription> get_HelicopterFunc() { }

	public bool get_IsBagSkin() { }

	public bool get_IsBodySkin() { }

	public bool get_IsCar() { }

	public bool get_IsCryptoCoins() { }

	public bool get_IsEmotion() { }

	public bool get_IsFBodySkin() { }

	public bool get_IsHelicopter() { }

	public bool get_IsKeychainSkin() { }

	public bool get_IsMaskSkin() { }

	public bool get_IsWeaponSkin() { }

	public CharacterKeychainDescription get_KeychainSkin() { }

	[CompilerGenerated]
	public Func<CharacterKeychainDescription> get_KeychainSkinFunc() { }

	public CharacterMaskDescription get_MaskSkin() { }

	[CompilerGenerated]
	public Func<CharacterMaskDescription> get_MaskSkinFunc() { }

	[CompilerGenerated]
	public int get_Price() { }

	public WeaponSkinDescription get_WeaponSkin() { }

	[CompilerGenerated]
	public Func<WeaponSkinDescription> get_WeaponSkinFunc() { }

	public IEnumItem GetSkin() { }

	public IEnumItem GetSkin(CharacterSexDescription sex) { }

	private static BattlePassPremiumRewardDescription New(int price, int cryptoCoinsPrice, int cryptoCoins, CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin, CharacterBagDescription bagSkin, CharacterMaskDescription maskSkin, CharacterKeychainDescription keychainSkin, WeaponSkinDescription weaponSkin, EmotionDescription emotion, CarDescription car, HelicopterDescription helicopter) { }

	public static BattlePassPremiumRewardDescription Paid(int price, int cryptoCoinsPrice, CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin) { }

	public static BattlePassPremiumRewardDescription Paid(int price, int cryptoCoinsPrice, TItem item) { }

}

