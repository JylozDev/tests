namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSkinDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<WeaponBaseDescription> <WeaponBaseDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsDefault>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsAvailableOnStart>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <CompensationCryptoCoins>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsRequired>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x38

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cryptoCoinsPrice", "imprisonmentYearsRequired"})]
	public ValueTuple<Int32, Int32> BuyParams
	{
		 get { } //Length: 81
	}

	public int CompensationCryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool HasPrice
	{
		 get { } //Length: 8
	}

	public int ImprisonmentYearsRequired
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsAvailableOnStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDefault
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponBaseDescription WeaponBaseDescription
	{
		 get { } //Length: 37
	}

	public Func<WeaponBaseDescription> WeaponBaseDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponSkinDescription(string id, int index, Func<WeaponBaseDescription> weaponBaseDescriptionFunc, bool isDefault, bool isAvailableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0) { }

	public ValueTuple<Int32, Int32> get_BuyParams() { }

	[CompilerGenerated]
	public int get_CompensationCryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public bool get_HasPrice() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsRequired() { }

	[CompilerGenerated]
	public bool get_IsAvailableOnStart() { }

	[CompilerGenerated]
	public bool get_IsDefault() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	public WeaponBaseDescription get_WeaponBaseDescription() { }

	[CompilerGenerated]
	public Func<WeaponBaseDescription> get_WeaponBaseDescriptionFunc() { }

}

