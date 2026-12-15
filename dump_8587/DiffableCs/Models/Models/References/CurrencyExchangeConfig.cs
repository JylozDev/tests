namespace Models.References;

[BinarySerializable]
public class CurrencyExchangeConfig
{
	[CompilerGenerated]
	private readonly long <SellCryptoDelay>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <SpreadSellCryptoDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <BuyCryptoDelay>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <SpreadBuyCryptoDelay>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <SellCryptoLimit>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <BuyCryptoLimit>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <CryptoCoinsPerTransactionLimit>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <ExchangeRateGap>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly long <RatePeriod>k__BackingField; //Field offset: 0x48

	public long BuyCryptoDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription BuyCryptoLimit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CryptoCoinsPerTransactionLimit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float ExchangeRateGap
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long RatePeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SellCryptoDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription SellCryptoLimit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SpreadBuyCryptoDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SpreadSellCryptoDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CurrencyExchangeConfig(long sellCryptoDelay, long spreadSellCryptoDelay, long buyCryptoDelay, long spreadBuyCryptoDelay, ExpiringResourceDescription sellCryptoLimit, ExpiringResourceDescription buyCryptoLimit, float exchangeRateGap, long ratePeriod, int cryptoCoinsPerTransactionLimit) { }

	[CompilerGenerated]
	public long get_BuyCryptoDelay() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_BuyCryptoLimit() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPerTransactionLimit() { }

	[CompilerGenerated]
	public float get_ExchangeRateGap() { }

	[CompilerGenerated]
	public long get_RatePeriod() { }

	[CompilerGenerated]
	public long get_SellCryptoDelay() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_SellCryptoLimit() { }

	[CompilerGenerated]
	public long get_SpreadBuyCryptoDelay() { }

	[CompilerGenerated]
	public long get_SpreadSellCryptoDelay() { }

}

