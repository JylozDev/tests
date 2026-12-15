namespace Models.Data;

public class CurrencyExchangeExpiringResourceData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SellCryptoTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SellCryptoAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <BuyCryptoTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BuyCryptoAmount>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int32> BuyCryptoAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> BuyCryptoTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SellCryptoAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SellCryptoTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CurrencyExchangeExpiringResourceData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BuyCryptoAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_BuyCryptoTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SellCryptoAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SellCryptoTs() { }

}

