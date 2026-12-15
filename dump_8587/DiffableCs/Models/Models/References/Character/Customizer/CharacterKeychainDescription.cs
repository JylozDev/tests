namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterKeychainDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsAvailable>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <CompensationCryptoCoins>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsRequired>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x30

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

	public bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterKeychainDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0) { }

	public ValueTuple<Int32, Int32> get_BuyParams() { }

	[CompilerGenerated]
	public int get_CompensationCryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public bool get_HasPrice() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsRequired() { }

	[CompilerGenerated]
	public bool get_IsAvailable() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

}

