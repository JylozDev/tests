namespace Models.References.Transaction;

[BinarySerializable]
public class TransactionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<TransactionTierDescription> <TierFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CryptoCoinsPackDescription> <CryptoCoinsPackFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<ShopPackDescription> <ShopPackFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> <SteamDescriptionsLazy>k__BackingField; //Field offset: 0x38

	public CryptoCoinsPackDescription CryptoCoinsPack
	{
		 get { } //Length: 37
	}

	public Func<CryptoCoinsPackDescription> CryptoCoinsPackFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShopPackDescription ShopPack
	{
		 get { } //Length: 37
	}

	public Func<ShopPackDescription> ShopPackFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SteamLanguageDescription, String> SteamDescriptions
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> SteamDescriptionsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TransactionTierDescription Tier
	{
		 get { } //Length: 37
	}

	public Func<TransactionTierDescription> TierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TransactionDescription(string id, int index, Func<TransactionTierDescription> tierFunc, Func<CryptoCoinsPackDescription> cryptoCoinsPackFunc, Func<ShopPackDescription> shopPackFunc, Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> steamDescriptionsLazy) { }

	public CryptoCoinsPackDescription get_CryptoCoinsPack() { }

	[CompilerGenerated]
	public Func<CryptoCoinsPackDescription> get_CryptoCoinsPackFunc() { }

	public ShopPackDescription get_ShopPack() { }

	[CompilerGenerated]
	public Func<ShopPackDescription> get_ShopPackFunc() { }

	public IReadOnlyDictionary<SteamLanguageDescription, String> get_SteamDescriptions() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>> get_SteamDescriptionsLazy() { }

	public TransactionTierDescription get_Tier() { }

	[CompilerGenerated]
	public Func<TransactionTierDescription> get_TierFunc() { }

}

