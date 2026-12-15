namespace Models.References.Transaction;

[BinarySerializable]
public class TransactionTierDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <SteamProductId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SteamCurrencyDescription, Int32>> <SteamPriceAmountsLazy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> <SteamDescriptionsLazy>k__BackingField; //Field offset: 0x30

	public IReadOnlyDictionary<SteamLanguageDescription, String> SteamDescriptions
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> SteamDescriptionsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SteamCurrencyDescription, Int32> SteamPriceAmounts
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SteamCurrencyDescription, Int32>> SteamPriceAmountsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SteamProductId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TransactionTierDescription(string id, int index, int steamProductId, Lazy<IReadOnlyDictionary`2<SteamCurrencyDescription, Int32>> steamPriceAmountsLazy, Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> steamDescriptionsLazy) { }

	public IReadOnlyDictionary<SteamLanguageDescription, String> get_SteamDescriptions() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> get_SteamDescriptionsLazy() { }

	public IReadOnlyDictionary<SteamCurrencyDescription, Int32> get_SteamPriceAmounts() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SteamCurrencyDescription, Int32>> get_SteamPriceAmountsLazy() { }

	[CompilerGenerated]
	public int get_SteamProductId() { }

}

